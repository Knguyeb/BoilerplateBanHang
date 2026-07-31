using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System;

namespace BoilerplateBanHang.Categories.DTO
{
    [AutoMapTo(typeof(Category))]
    public class CreateCategoryDTO
    {
        public string CategoryCode { get; set; }
        public string Name { get; set; } = String.Empty;
    }
}