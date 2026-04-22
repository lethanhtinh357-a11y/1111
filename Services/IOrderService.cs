using SupermarketManagement.Models;
using X.PagedList;

namespace SupermarketManagement.Services
{
    public interface IOrderService
    {
        Task<IPagedList<Order>> GetPagedOrdersAsync(string? status, DateTime? from, DateTime? to, int page);
        Task<Order?> GetDetailAsync(int id);
        Task UpdateStatusAsync(int id, string status);
        Task CancelAsync(int id);
    }
}

