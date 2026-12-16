using System.Text.Json.Serialization;

namespace GetSalesOrder.Models
{
    public sealed class SalesOrderUpdateRequest
    {
        [JsonPropertyName("customerNumber")]
        public string CustomerNumber { get; init; } = string.Empty;
    }
}
