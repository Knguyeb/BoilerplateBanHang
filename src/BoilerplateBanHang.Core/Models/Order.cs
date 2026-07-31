using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoilerplateBanHang.Models
{
    public class Order : Entity<int>
    {
        public string OrderCode { get; set; }
        public decimal TotalAmount { get; set; }
        public int PointsEarned { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public int CustomerID { get; set; }
        [ForeignKey(nameof(CustomerID))]
        public virtual Customer Customer { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
