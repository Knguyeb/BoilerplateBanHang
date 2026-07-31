using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;

namespace BoilerplateBanHang.Models
{
    public class Brand : Entity<int>
    {
        public String BrandCode { get; set; }
        public String Name { get; set; } = String.Empty;
    }
}
