using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;

namespace BoilerplateBanHang.Customers.DTO
{
    [AutoMap(typeof(Customer))]
    public class CustomerDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int RewardPoints { get; set; } 
        public int? MembershipTierId { get; set; }
        public string MembershipTierName { get; set; }
    }
}
