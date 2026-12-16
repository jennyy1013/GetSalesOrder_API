using System.Net.Http.Headers;
using System.Net.Http.Json;
using GetSalesOrder.Models;

namespace GetSalesOrder.Services
{
    public sealed class SalesOrderService(HttpClient httpClient, IConfiguration configuration) : ISalesOrderService
    {
        public async Task<SalesOrderDto?> FindByNumberAsync(string orderNumber, CancellationToken cancellationToken)
        {
            var endpoint = configuration["BusinessCentral:SalesOrdersEndpoint"]
                ?? throw new InvalidOperationException("Sales Orders API endpoint is not configured.");

            var accessToken = configuration["BusinessCentral:AccessToken"];
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException("Business Central access token is not configured.");
            }

            var escapedOrderNumber = orderNumber.Replace("'", "''", StringComparison.Ordinal);
            var filter = Uri.EscapeDataString($"number eq '{escapedOrderNumber}'");

            using var request = new HttpRequestMessage(HttpMethod.Get, $"{endpoint}?$filter={filter}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            using var response = await httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<SalesOrdersResponse>(cancellationToken: cancellationToken);
            if (result?.Value is null)
            {
                throw new System.Text.Json.JsonException("The API response did not contain a sales order list.");
            }

            return result.Value.FirstOrDefault();
        }

        public async Task UpdateCustomerNumberAsync(Guid orderId, string customerNumber, string etag, CancellationToken cancellationToken)
        {
            var endpoint = configuration["BusinessCentral:SalesOrdersEndpoint"]
                ?? throw new InvalidOperationException("Sales Orders API endpoint is not configured.");

            var accessToken = configuration["BusinessCentral:AccessToken"];
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException("Business Central access token is not configured.");
            }

            if (string.IsNullOrWhiteSpace(etag))
            {
                throw new InvalidOperationException("The sales order ETag is required for an update.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Patch, $"{endpoint}({orderId})");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Headers.TryAddWithoutValidation("If-Match", etag);
            request.Content = JsonContent.Create(new SalesOrderUpdateRequest { CustomerNumber = customerNumber });

            using var response = await httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
    }
}
