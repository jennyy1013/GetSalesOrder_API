using System.ComponentModel.DataAnnotations;
using System.Net;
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

        [BindProperty]
        public string? CustomerNumber { get; set; }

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
                else
                {
                    CustomerNumber = SalesOrder.CustomerNumber;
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

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var orderNumber = SalesOrderNumber!.Trim();
            var newCustomerNumber = CustomerNumber?.Trim();

            try
            {
                SalesOrder = await salesOrderService.FindByNumberAsync(orderNumber, HttpContext.RequestAborted);

                if (SalesOrder is null)
                {
                    Message = $"No sales order was found for '{orderNumber}'. Nothing was updated.";
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(newCustomerNumber))
                {
                    ModelState.AddModelError(nameof(CustomerNumber), "Enter a customer number.");
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(SalesOrder.ETag))
                {
                    throw new InvalidOperationException("Business Central did not return an ETag for the sales order.");
                }

                await salesOrderService.UpdateCustomerNumberAsync(SalesOrder.Id, newCustomerNumber, SalesOrder.ETag, HttpContext.RequestAborted);
                CustomerNumber = newCustomerNumber;
                Message = $"Sales order '{orderNumber}' customer number updated successfully.";
            }
            catch (HttpRequestException exception)
            {
                logger.LogError(exception, "Business Central sales order update failed.");
                Message = exception.StatusCode switch
                {
                    HttpStatusCode.PreconditionFailed => "The sales order changed since it was loaded. Search again, then retry the update.",
                    HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "Business Central rejected the request. Check that your access token is valid and has permission to update sales orders.",
                    _ => "The customer number could not be updated. Check the customer number and try again."
                };
            }
            catch (JsonException exception)
            {
                logger.LogError(exception, "Business Central returned an unexpected response during update.");
                Message = "Business Central returned data the application could not read.";
            }
            catch (InvalidOperationException exception)
            {
                logger.LogError(exception, "Business Central API configuration or update data is incomplete.");
                Message = "The Business Central API settings or order version information are missing.";
            }

            return Page();
        }
    }
}
