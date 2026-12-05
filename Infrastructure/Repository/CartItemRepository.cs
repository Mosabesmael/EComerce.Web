using Domain.Entity;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repository
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _context;

        public CartItemRepository (AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task ClearAsync(int cartid)
        {
            var items =await _context.CartItems
                .Where(id => id.CartId == cartid)
                .ToListAsync();
             _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<CartItem>> GetByCartIdAsync(int cartid)
        {
            return await _context.CartItems
                .AsNoTracking()
                .Include(i => i.Product)
                .Where(i => i.CartId == cartid)
                .ToListAsync();
        }

        public async Task<CartItem?> GetByIdAsync(int id)
        {
            return await _context.CartItems
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.Id == id);

        }

        public async Task UpdateAsync(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
            await _context.SaveChangesAsync(); 
        }

        public async Task<bool> ExistsByProductIdAsync(int productId)
        {
            return await _context.CartItems
                .AnyAsync(item => item.ProductId == productId);
        }
    }
}
