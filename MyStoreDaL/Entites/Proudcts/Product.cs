using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreDaL.Entites.Proudcts
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }

        public int ProductTypeId { get; set; }      // FK للنوع
        public ProductType ProductType { get; set; }

        public int ProductBrandId { get; set; }     // FK للماركة
        public ProductBrand ProductBrand { get; set; }
    }
}

