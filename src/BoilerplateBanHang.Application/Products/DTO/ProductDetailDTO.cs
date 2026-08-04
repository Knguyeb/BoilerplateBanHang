using System;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;

namespace BoilerplateBanHang.Products.DTO
{
    [AutoMap(typeof(Product))]
    public class ProductDetailDTO
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int BrandID { get; set; }
        public string BrandName { get; set; }     // Dùng để hiển thị tên hãng trên trang chi tiết
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }  // Dùng để hiển thị tên danh mục
    }
}