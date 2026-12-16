using System.Text.Json.Serialization;

namespace GetSalesOrder.Models
{
    public sealed class SalesOrderDto
    {
        [JsonPropertyName("@odata.etag")]
        public string? ETag { get; init; }

        [JsonPropertyName("id")]
        public Guid Id { get; init; }

        [JsonPropertyName("number")]
        public string Number { get; init; } = string.Empty;

        [JsonPropertyName("customerNumber")]
        public string CustomerNumber { get; init; } = string.Empty;

        [JsonPropertyName("documentDate")]
        public DateOnly? DocumentDate { get; init; }
    }

    public sealed class SalesOrdersResponse
    {
        [JsonPropertyName("value")]
        public List<SalesOrderDto>? Value { get; init; }
    }
}
