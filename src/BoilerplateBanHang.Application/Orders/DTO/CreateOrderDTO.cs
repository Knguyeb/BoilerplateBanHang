using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Orders.DTO
{
    [AutoMap(typeof(Order))]
    public class CreateOrderDTO
    {
        public int CustomerId { get; set; }
        public List<CreateOrderDetailDTO> Items { get; set; } = new List<CreateOrderDetailDTO>();
    }
}
