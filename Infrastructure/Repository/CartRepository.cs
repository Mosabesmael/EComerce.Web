using Domain.Entity;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Cart cart)
        {
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();

        }

        public async Task<Cart?> GetByIdAsync(int id)
        {

            return await _context.Carts.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Cart?> GetByUserAsync(int userid)
        {
            return await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(c => c.UserId == userid);
        }

        public async Task UpdateAsync(Cart cart)
        {
            _context.Carts.Update(cart);
            await _context.SaveChangesAsync();
        }
    }
}
