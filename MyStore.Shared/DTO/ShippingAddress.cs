using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using MyStore.Shared.DTO;

namespace MyStoreDaL.Helper
{
    public class ShippingAddress
    {
        [JsonPropertyName("name")]
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        [JsonPropertyName("line1")]
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }

}
