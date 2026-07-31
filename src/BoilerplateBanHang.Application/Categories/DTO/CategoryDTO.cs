using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System;

namespace BoilerplateBanHang.Categories.DTO
{
    [AutoMap(typeof(Category))]
    public class CategoryDTO
    {
        public int Id { get; set; }
        public string CategoryCode { get; set; }
        public string Name { get; set; } = String.Empty;
    }
}