using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Application.Application.DTOs
{
    public class CreateSaleDto
    {
        public List<SaleItemDto> Items { get; set; }
    }

    public class SaleItemDto
    {
        public string Barcode { get; set; }
        public int Quantity { get; set; }
    }
}
