using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagement.BLL.Services;
using OrderManagement.DAL.Models;

namespace OrderManagement.WebApp.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IOrderService _orderService;

        public IndexModel(ILogger<IndexModel> logger, IOrderService orderService)
        {
            _logger = logger;
            _orderService = orderService;
        }

        public List<Order> Orders { get; set; }

        public async Task OnGet() => Orders = await _orderService.GetOrdersAsync();
    }
}
