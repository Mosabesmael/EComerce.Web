using Application.DTOs.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfasces
{
    public  interface ICartService
    {
        Task<CartDto?> GetCartDtoAsync(int userId);

        Task<CartItemDto> CreateAsync(int userId, CreateCartItemDto createCcartItemDto);

        Task<bool> UpdateAsync(int id, UpdateCartItemDto updateCartItemDto ,int cartItemId);

        Task<bool> DeleteAsync(int id , int cartItemId);

    }
}
