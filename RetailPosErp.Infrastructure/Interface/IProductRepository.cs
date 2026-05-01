using RetailPosErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Infrastructure.Interface
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product> CreateAsync(Product product);
        Task<Product> AddAsync(Product product);
        Task<Product> GetByBarcodeAsync(string barcode);
        Task UpdateAsync(Product product);        
    }
}
