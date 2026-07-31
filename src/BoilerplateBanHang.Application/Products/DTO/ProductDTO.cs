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
    public class ProductDTO
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string FormattedPrice { get; set; }
        public int Stock { get; set; }  
        public int BrandID { get; set; }
        public string BrandName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }
}
