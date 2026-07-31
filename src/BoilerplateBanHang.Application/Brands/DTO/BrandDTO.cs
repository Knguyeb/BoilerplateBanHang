using Abp.AutoMapper; // Bắt buộc phải có using này
using BoilerplateBanHang.Models; // Gọi đến thư mục chứa class Brand
using System;

namespace BoilerplateBanHang.Brands.DTO
{
    // Báo cho hệ thống biết: Hãy tự động lấy dữ liệu từ bảng Brand đổ vào đây
    [AutoMap(typeof(Brand))]
    public class BrandDTO
    {
        public int Id { get; set; }
        public String BrandCode { get; set; }
        public String Name { get; set; } = String.Empty;
    }
}