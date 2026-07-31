using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;

namespace BoilerplateBanHang.Orders.DTO
{
    [AutoMap(typeof(OrderDetail))]
    public class OrderDetailDTO
    {
        public int Id { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string FormattedUnitPrice { get; set; }
    }
}
