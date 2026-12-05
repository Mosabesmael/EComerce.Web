using Application.DTOs.Cart;
using Application.Interfasces;
using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Services
{
    public class CartService : ICartService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;

        public CartService ( 
            ICartRepository cartRepository ,
            IProductRepository productRepository ,
            ICartItemRepository cartItemRepository)
        {
            _productRepository = productRepository;
             _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
        }

        private CartDto ToDto (Cart cart)
        {
            return new CartDto
            {
                Id = cart.Id,
                Items = cart.Items
                    .Select(item => ToCartItemDto(item, item.Product.Name))
                    .ToList()
            };
        }
        private CartItemDto ToCartItemDto(CartItem item, string productName)
        {
            return new CartItemDto
            {
                Id = item.Id ,
                ProductName = productName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            };
        }

        public async Task<CartDto?> GetCartDtoAsync(int userId)
        {
            var cart = await _cartRepository.GetByUserAsync(userId);
            if (cart is null)
            {
                return null;
            }
            
            return ToDto(cart);

        }

        public async Task<CartItemDto> CreateAsync(int userId, CreateCartItemDto createCartItemDto)
        {
            if (createCartItemDto.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be positive");
            }

            var product = await _productRepository.GetByIdAsync(createCartItemDto.ProductId);
            if (product is null)
            {
                throw new ArgumentException("Product not found");
            }

            var cart = await _cartRepository.GetByUserAsync(userId);
            if (cart is null)
            {
                cart = new Cart
                {
                    UserId = userId
                };
                await _cartRepository.AddAsync(cart);
            }

            var existingItem = cart.Items.FirstOrDefault(item => item.ProductId == product.Id);
            if (existingItem is not null)
            {
                existingItem.Quantity = checked(existingItem.Quantity + createCartItemDto.Quantity);
                await _cartItemRepository.UpdateAsync(existingItem);
                return ToCartItemDto(existingItem, product.Name);
            }

            var cartItem = new CartItem
            {
                CartId = cart.Id,
                Quantity = createCartItemDto.Quantity,
                ProductId = product.Id,
                UnitPrice = product.Price
            };
            await _cartItemRepository.AddAsync(cartItem);
            return ToCartItemDto(cartItem, product.Name);
        }

        public async Task<bool> UpdateAsync(int userId, UpdateCartItemDto updateCartItemDto , int cartItemId)
        {
            if (updateCartItemDto.Quantity <= 0)
            {
                throw new ArgumentException("Quantity must be positive.");
            }

            var cart = await _cartRepository.GetByUserAsync(userId);
            var item = cart?.Items.FirstOrDefault(item => item.Id == cartItemId);
            if (item is null)
            {
                return false;
            }
            item.Quantity = updateCartItemDto.Quantity;
            await _cartItemRepository.UpdateAsync(item);
            return true;

        }

        public async Task<bool> DeleteAsync(int userId , int cartItemId)
        {
            
            var cart = await _cartRepository.GetByUserAsync(userId);
            var item = cart?.Items.FirstOrDefault(item => item.Id == cartItemId);
            if ( item is null)
            {
                return false;
            }
            await _cartItemRepository.DeleteAsync(item);
            return true;
        }



    }
}
