using RetailPosErp.Application.Application.DTOs;
using RetailPosErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.Interface
{
    public interface ISaleService
    {
        Task<string> CreateSale(CreateSaleDto dto);
        Task<List<Sale>> GetPendingSyncSalesAsync();
        Task MarkAsSyncedAsync(Guid saleId);
    }
}
