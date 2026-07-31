using Abp.AutoMapper;
using BoilerplateBanHang.Models;
using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.MembershipTiers.DTO
{
    [AutoMapTo(typeof(MembershipTier))]
    public class CreateMembershipTierDTO
    {
        [Required(ErrorMessage = "Tên hạng không được để trống")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Số điểm tối thiểu không được để trống")]
        public int MinPoints { get; set; }
    }
}