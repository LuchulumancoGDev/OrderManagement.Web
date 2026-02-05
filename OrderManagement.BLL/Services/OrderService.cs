using OrderManagement.DAL.Models;
using OrderManagement.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.BLL.Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task CreateOrderAsync(Order order)
        {
            if(string.IsNullOrEmpty(order.CustomerName))
            {
                throw new ArgumentException("Customer name is required.");
            }

            if(order.OrderDate == default)
            {
                throw new ArgumentException("Order date is required.");
            }

            await _orderRepository.AddAsync(order);
        }

        public Task DeleteOrderAsync(int id)=>
            _orderRepository.DeleteAsync(id);

        public Task<Order?> GetOrderAsync(int id)=>
            _orderRepository.GetAsync(id);

        public Task<List<Order>> GetOrdersAsync()=>
            _orderRepository.GetAllAsync();

        public Task UpdateOrderAsync(Order order)=>
            _orderRepository.UpdateAsync(order);
    }
}
