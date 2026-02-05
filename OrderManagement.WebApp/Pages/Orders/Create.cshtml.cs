using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrderManagement.BLL.Services;

namespace OrderManagement.WebApp.Pages.Orders;

public class CreateModel : PageModel
{
    private readonly IOrderService _orderService;

    [BindProperty]
    public DAL.Models.Order Order { get; set; }
    public CreateModel(IOrderService orderService)
    {
        _orderService = orderService;
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        await _orderService.CreateOrderAsync(Order);
        return RedirectToPage("Index");
    }
}
