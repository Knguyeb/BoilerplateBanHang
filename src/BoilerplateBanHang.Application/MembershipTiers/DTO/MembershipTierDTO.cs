using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using BoilerplateBanHang.Models;

namespace BoilerplateBanHang.MembershipTiers.DTO
{
    [AutoMap(typeof(MembershipTier))]
    public class MembershipTierDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MinPoints { get; set; }
    }
}