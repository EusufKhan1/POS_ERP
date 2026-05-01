using RetailPosErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Infrastructure.Interface
{
    public interface ISaleRepository
    {
        Task<Sale> CreateSaleAsync(Sale sale);
        Task<List<Sale>> GetPendingSyncSalesAsync();
        Task MarkAsSyncedAsync(Guid saleId);
        Task<Sale> AddAsync(Sale sale);
        Task<List<Sale>> GetPendingSalesAsync();
        Task MarkAsSynced(int saleId);
    }
}
