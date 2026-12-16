using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using GetSalesOrder.Models;
using GetSalesOrder.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;



namespace GetSalesOrder.Pages
{
    public class IndexModel(ISalesOrderService salesOrderService, ILogger<IndexModel> logger) : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Enter a sales order number.")]
        public string? SalesOrderNumber { get; set; }

        public SalesOrderDto? SalesOrder { get; private set; }
        public string? Message { get; private set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) 
            {
                return Page();
            }

            var orderNumber = SalesOrderNumber!.Trim();

            try
            {
                SalesOrder = await salesOrderService.FindByNumberAsync(orderNumber, HttpContext.RequestAborted);

                if (SalesOrder is null)
                {
                    Message = $"No sales order was found for '{orderNumber}'.";
                }
            }
            catch (HttpRequestException exception)
            {
                logger.LogError(exception, "Business Central sales order request failed.");
                Message = "The lookup failed. Check your connection and access token, then try again.";
            }
            catch (JsonException exception)
            {
                logger.LogError(exception, "Business Central returned an unexpected response.");
                Message = "Business Central returned data the application could not read.";
            }
            catch (InvalidOperationException exception)
            {
                logger.LogError(exception, "Business Central API configuration is incomplete.");
                Message = "The Business Central API settings or access token are missing.";
            }

            return Page();
        }
    }
}
