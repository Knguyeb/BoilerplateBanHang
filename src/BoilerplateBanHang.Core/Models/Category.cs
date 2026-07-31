using Abp.Domain.Entities;
using System;

namespace BoilerplateBanHang.Models
{
    public class Category : Entity<int>
    {
        public string CategoryCode { get; set; }
        public string Name { get; set; } = String.Empty;
    }
}