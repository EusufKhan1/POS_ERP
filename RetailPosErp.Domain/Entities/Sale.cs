using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Domain.Entities
{
    public class Sale
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string SaleNumber { get; set; }

        public DateTime Timestamp { get; set; }

        public List<SaleItem> Items { get; set; }

        public decimal TotalAmount { get; set; }

        public SyncStatus SyncStatus { get; set; }
        public int RetryCount { get; set; }

        public string DeviceId { get; set; } // POS machine
    }
}
