using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Models
{
    public class Product : Entity<int>
    {
        public String ProductCode { get; set; }
        public String Name { get; set; } = String.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public int BrandId { get; set; }
        [ForeignKey(nameof(BrandId))]
        public virtual Brand Brand { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }
    }
}
