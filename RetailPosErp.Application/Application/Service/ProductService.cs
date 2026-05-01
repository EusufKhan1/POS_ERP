using Newtonsoft.Json;
using RetailPosErp.Application.Application.Common;
using RetailPosErp.Application.Application.Interface;
using RetailPosErp.Domain.Entities;
using RetailPosErp.Infrastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.Service
{
    public class ProductService : IProductService
    {

        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<string> AddAsync(Product product)
        {
            try
            {
                var data = await _productRepository.AddAsync(product);
                var response = ApiResponse<Product>.SuccessResponse(data, "User created successfully");
                return JsonConvert.SerializeObject(response);
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(ApiResponse<string>.Failed(ex.Message));
            }
        }

        public async Task<Product> CreateAsync(Product product)
        {
            throw new NotImplementedException();

        }

        public async Task<string> GetAllAsync()
        {
            try
            {
                var data = await _productRepository.GetAllAsync();

                if (data == null)
                    return JsonConvert.SerializeObject(ApiResponse<string>.Failed("Product not Found"));
                else
                    return JsonConvert.SerializeObject(ApiResponse<List<Product>>.SuccessResponse(data, "Product data  list retrive successfully"));

            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(ApiResponse<string>.Failed(ex.Message));

            }
        }

        public async Task<Product> GetByBarcodeAsync(string barcode)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(Product product)
        {
            throw new NotImplementedException();
        }

        
    }
}
