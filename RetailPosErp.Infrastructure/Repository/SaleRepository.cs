using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RetailPosErp.Domain;
using RetailPosErp.Domain.Entities;
using RetailPosErp.Infrastructure.Data;
using RetailPosErp.Infrastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Infrastructure.Repository
{
    public class SaleRepository : ISaleRepository
    {

        private readonly AppDbContext _context;       
        public SaleRepository(AppDbContext context)
        {
            _context = context;          
        }


        public async Task<Sale> AddAsync(Sale sale)
        {
            try
            {
                await _context.Sales.AddAsync(sale);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
            return sale;
           
        }

        public Task<Sale> CreateSaleAsync(Sale sale)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Sale>> GetPendingSalesAsync()
        {
            return await _context.Sales
                .Where(x => x.SyncStatus == SyncStatus.Pending)
                .Include(x => x.Items)
                .ToListAsync();
        }

        public Task<List<Sale>> GetPendingSyncSalesAsync()
        {
            throw new NotImplementedException();
        }

        public async Task MarkAsSynced(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            sale.SyncStatus = SyncStatus.Synced;

            await _context.SaveChangesAsync();
        }

        public Task MarkAsSyncedAsync(Guid saleId)
        {
            throw new NotImplementedException();
        }
    }
}
