using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyStoreDaL.Helper;

namespace MyStore.Shared.DTO
{
    public class CreateOrderDto
    {
        public string CartId { get; set; }
        public int deliveryMethodId { get; set; }

        public ShippingAddress ShippingAddress { get; set; }  // بدل ShippingAddressDto
    }

}
