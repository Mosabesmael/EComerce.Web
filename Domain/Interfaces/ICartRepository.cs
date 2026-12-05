using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public  interface ICartRepository
    {
        Task<Cart?> GetByIdAsync(int id);
        Task<Cart?> GetByUserAsync(int userid);
        Task AddAsync(Cart cart);
        Task UpdateAsync(Cart cart);
        Task DeleteAsync(Cart cart);

    }
}
