using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.Interface
{
    public interface ISyncService
    {
        Task SyncSalesAsync();
    }
}
