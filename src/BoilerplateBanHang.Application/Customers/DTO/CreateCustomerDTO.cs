using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Customers.DTO
{
    [AutoMap(typeof(Customer))]
    public class CreateCustomerDTO
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
