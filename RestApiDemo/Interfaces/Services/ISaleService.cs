using RestApiDemo.Entities;
using RestApiDemo.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestApiDemo.Interfaces.Services
{
    public interface ISaleService
    {
        Task<IEnumerable<Sale>> GetSalesAsync();
        Task<Sale?> GetSaleByIdAsync(int id);
        Task<bool> CreateSaleAsync(int customerId, List<CartItem> cart);
    }
}
