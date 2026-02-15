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

        public Address Address { get; set; }  // بدل ShippingAddressDto
    }

}
