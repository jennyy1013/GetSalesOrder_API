using GetSalesOrder.Models;

namespace GetSalesOrder.Services
{
    public interface ISalesOrderService
    {
        Task<SalesOrderDto?> FindByNumberAsync(
            string orderNumber,
            CancellationToken cancellationToken);
    }
}
