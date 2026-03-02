using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStore.Shared.DTO
{
    namespace MyStore.Shared.DTO
    {
        public class OrderItemDto
        {
            public int ProductId { get; set; }      // From ItemOrdered.ProductItemId
            public string ProductName { get; set; } // From ItemOrdered.ProductName
            public string PictureUrl { get; set; }  // From ItemOrdered.PictureUrl
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }
    }
}
