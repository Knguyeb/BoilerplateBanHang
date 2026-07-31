using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Orders.DTO
{
    [AutoMap(typeof(OrderDetail))]
    public class CreateOrderDetailDTO
    {
        public int ProductID{ get; set; }
        public int Quantity { get; set; }
    }
}
