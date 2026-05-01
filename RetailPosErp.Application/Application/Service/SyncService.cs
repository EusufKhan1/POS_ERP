using RetailPosErp.Application.Application.Interface;
using RetailPosErp.Domain;
using RetailPosErp.Infrastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.Service
{
    public class SyncService : ISyncService
    {
        private readonly ISaleRepository _saleRepo;
        private readonly HttpClient _http;

        public SyncService(ISaleRepository saleRepo, HttpClient http)
        {
            _saleRepo = saleRepo;
            _http = http;
        }

        public async Task SyncSalesAsync()
        {
            var sales = await _saleRepo.GetPendingSalesAsync();

            foreach (var sale in sales)
            {
                try
                {
                    var res = await _http.PostAsJsonAsync("/sync-sales", sale);

                    if (res.IsSuccessStatusCode)
                    {
                        await _saleRepo.MarkAsSynced(sale.Id);
                    }
                    else
                    {
                        sale.RetryCount++;
                    }
                }
                catch
                {
                    sale.RetryCount++;

                    if (sale.RetryCount > 5)
                        sale.SyncStatus = SyncStatus.Failed;
                }
            }
        }
    }
}
