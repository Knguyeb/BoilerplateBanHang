using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System;
using System.Collections.Generic;

namespace BoilerplateBanHang.Orders.DTO
{
    [AutoMap(typeof(Order))]
    public class OrderDTO
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
