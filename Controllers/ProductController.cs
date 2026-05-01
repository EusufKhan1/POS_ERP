using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RetailPosErp.Application.Application.Interface;
using RetailPosErp.Domain.Entities;
using RetailPosErp.Infrastructure.Interface;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RetailPosErp.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            try
            {
                await _productService.AddAsync(product);
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest("Product Save Failed");
            }

        }


        [HttpGet]
        public async Task<IActionResult> GetAllProduct()
        {
            try
            {
                return Ok(await _productService.GetAllAsync());
            }
            catch (Exception ex)
            {
                return BadRequest("");

            }


        }
    }
}


