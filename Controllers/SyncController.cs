using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RetailPosErp.Domain.Entities;

namespace RetailPosErp.API.Controllers
{
    [ApiController]
    [Route("sync-sales")]
    public class SyncController : ControllerBase
    {
        private static List<Sale> db = new();

        [HttpPost]
        public IActionResult Sync([FromBody] Sale sale)
        {
            if (db.Any(x => x.SaleNumber == sale.SaleNumber))
                return Ok("Duplicate");

            db.Add(sale);

            return Ok("Synced");
        }
    }
}
