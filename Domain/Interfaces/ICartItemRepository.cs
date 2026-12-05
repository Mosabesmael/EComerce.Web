using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public  interface ICartItemRepository
    {
        Task<CartItem?> GetByIdAsync(int id);
        Task<IReadOnlyList<CartItem>> GetByCartIdAsync(int cartid);
        Task AddAsync(CartItem cartItem);
        Task UpdateAsync(CartItem cartItem);
        Task DeleteAsync(CartItem cartItem);
        Task ClearAsync(int cartid);

        Task<bool> ExistsByProductIdAsync(int productId);
    }
}
