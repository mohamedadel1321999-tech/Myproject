using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStore.Shared.DTO
{
    public class PaymentDto
    {
        public string OrderId { get; set; }
        public string PaymentIntentId { get; set; }
    }
}
