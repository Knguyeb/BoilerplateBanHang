using Abp.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoilerplateBanHang.Models
{
    public class Customer : Entity<int>
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int RewardPoints { get; set; } = 0;
        public int? MembershipTierId { get; set; } 

        [ForeignKey(nameof(MembershipTierId))]
        public virtual MembershipTier MembershipTier { get; set; }
    }
}
