using Abp.Domain.Entities;

namespace BoilerplateBanHang.Models
{
    public class MembershipTier : Entity<int>
    {
        public string Name { get; set; } = string.Empty;
        public int MinPoints { get; set; }
    }
}