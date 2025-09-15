using Microsoft.EntityFrameworkCore;
using RestApiDemo.Data;
using RestApiDemo.Entities;
using RestApiDemo.Interfaces.Services;
using RestApiDemo.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestApiDemo.Services
{
    public class SaleService : ISaleService
    {
        private readonly ApplicationDbContext _context;

        public SaleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateSaleAsync(int customerId, List<CartItem> cart)
        {
          
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    foreach (var item in cart)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);

                        if (product == null || product.StockQuantity < item.Quantity)
                        {
                            await transaction.RollbackAsync();
                            return false; 
                        }

                        product.StockQuantity -= item.Quantity;
                        _context.Products.Update(product);

                        var sale = new Sale
                        {
                            CustomerId = customerId,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            TotalPrice = item.Price * item.Quantity,
                            SaleDate = DateTime.UtcNow
                        };
                        _context.Sales.Add(sale);
                    }

                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return true; 
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    return false; 
                }
            }
        }

        public Task<Sale?> GetSaleByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Sale>> GetSalesAsync()
        {
            return await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Product)
                .ToListAsync();
        }
    }
}

