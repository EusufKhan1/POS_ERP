using RetailPosErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.Interface
{
    public interface IProductService
    {
        Task<string> GetAllAsync();
        Task<Product> CreateAsync(Product product);
        Task<string> AddAsync(Product product);       
        Task<Product> GetByBarcodeAsync(string barcode);
        Task UpdateAsync(Product product);
    }
}
