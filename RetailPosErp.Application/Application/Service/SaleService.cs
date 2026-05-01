using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RetailPosErp.Application.Application.Common;
using RetailPosErp.Application.Application.DTOs;
using RetailPosErp.Application.Application.Interface;
using RetailPosErp.Domain;
using RetailPosErp.Domain.Entities;
using RetailPosErp.Infrastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.Service
{
    public class SaleService : ISaleService
    {        

        private readonly IProductRepository _productRepo;
        private readonly ISaleRepository _saleRepo;

        public SaleService(IProductRepository productRepo, ISaleRepository saleRepo)
        {
            _productRepo = productRepo;
            _saleRepo = saleRepo;
        }

        public async Task<string> CreateSale(CreateSaleDto dto)
        {
            try
            {

                var sale = new Sale
                {
                    SaleNumber = $"SALE-{DateTime.UtcNow.Ticks}",
                    Timestamp = DateTime.UtcNow,
                    SyncStatus = SyncStatus.Pending,
                    Items = new List<SaleItem>()
                };

                decimal total = 0;

                foreach (var item in dto.Items)
                {
                    var product = await _productRepo.GetByBarcodeAsync(item.Barcode);

                    if (product == null)
                        throw new Exception("Product not found");

                    if (product.StockQuantity < item.Quantity)
                        throw new Exception("Insufficient stock");

                    product.StockQuantity -= item.Quantity;

                    var saleItem = new SaleItem
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        LineTotal = product.Price * item.Quantity
                    };

                    total += saleItem.LineTotal;

                    sale.Items.Add(saleItem);

                    await _productRepo.UpdateAsync(product);
                }

                sale.TotalAmount = total;

                var data = await _saleRepo.AddAsync(sale);
                var response = ApiResponse<Sale>.SuccessResponse(data, "User created successfully");
                return JsonConvert.SerializeObject(response);
            }
            catch(Exception ex)
            {
                return JsonConvert.SerializeObject(ApiResponse<string>.Failed(ex.Message));
            }
            
        }

        public Task<List<Sale>> GetPendingSyncSalesAsync()
        {
            throw new NotImplementedException();
        }

        public Task MarkAsSyncedAsync(Guid saleId)
        {
            throw new NotImplementedException();
        }
    }
}
