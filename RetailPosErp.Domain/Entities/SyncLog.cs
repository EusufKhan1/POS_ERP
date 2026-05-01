using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Domain.Entities
{
    public class SyncLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public Guid SaleId { get; set; }

        public DateTime AttemptedAt { get; set; }

        public bool IsSuccess { get; set; }

        public string ResponseMessage { get; set; } = string.Empty;

        public int RetryCount { get; set; }
    }
}
