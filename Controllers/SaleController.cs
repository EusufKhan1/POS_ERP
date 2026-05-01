using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RetailPosErp.Application.Application.DTOs;
using RetailPosErp.Application.Application.Interface;
using RetailPosErp.Application.Application.Service;

namespace RetailPosErp.API.Controllers
{
    [ApiController]
    [Route("api/sales")]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _service;

        public SaleController(ISaleService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSaleDto dto)
        {
            var id = await _service.CreateSale(dto);
            return Ok(id);
        }
    }
}
