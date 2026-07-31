using Abp.AutoMapper; // Bắt buộc phải có using này
using BoilerplateBanHang.Models; // Gọi đến thư mục chứa class Brand
using System;

namespace BoilerplateBanHang.Brands.DTO
{
    // Báo cho hệ thống biết: Hãy lấy dữ liệu người dùng nhập ở đây để đẩy vào bảng Brand
    [AutoMapTo(typeof(Brand))]
    public class CreateBrandDTO
    {
        public String BrandCode { get; set; }
        public String Name { get; set; } = String.Empty;
    }
}