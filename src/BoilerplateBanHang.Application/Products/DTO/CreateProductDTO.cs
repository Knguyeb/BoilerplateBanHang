using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;

namespace BoilerplateBanHang.Products.DTO
{
    [AutoMap(typeof(Product))]
    public class CreateProductDTO
    {
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int BrandID { get; set; }
        public int CategoryID { get; set; }
    }
}
