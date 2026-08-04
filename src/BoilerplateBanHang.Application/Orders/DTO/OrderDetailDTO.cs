using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System;
using System.Collections.Generic;

namespace BoilerplateBanHang.Orders.DTO
{
    [AutoMap(typeof(OrderDetail))]
    public class OrderDetailDTO
    {
        public int Id { get; set; }
        public string OrderCode { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public decimal TotalAmount { get; set; }
        public int PointsEarned { get; set; }
        public List<OrderItemDTO> Items { get; set; }
    }
}
