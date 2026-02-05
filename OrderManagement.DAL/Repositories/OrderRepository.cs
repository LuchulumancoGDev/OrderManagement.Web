using Microsoft.EntityFrameworkCore;
using OrderManagement.DAL.Database;
using OrderManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.DAL.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderManagementContext _context;

        public OrderRepository(OrderManagementContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }

        }

        public async Task<List<Order>> GetAllAsync()
        {
           return await _context.Orders.Include(o=>o.Lines).ToListAsync();
        }

        public async Task<Order?> GetAsync(int id)
        {
            return await _context.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task UpdateAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}
