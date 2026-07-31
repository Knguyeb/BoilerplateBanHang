using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoilerplateBanHang.Models
{
    public class OrderDetail : Entity<int>
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; }

        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public virtual Order Order { get; set; }
    }
}