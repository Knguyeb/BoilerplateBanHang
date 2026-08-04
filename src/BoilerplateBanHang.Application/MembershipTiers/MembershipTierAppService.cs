using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using BoilerplateBanHang.MembershipTiers.DTO;
using BoilerplateBanHang.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BoilerplateBanHang.MembershipTiers
{
    [AbpAuthorize]
    public class MembershipTierAppService : ApplicationService
    {
        private readonly IRepository<MembershipTier, int> _membershipTierRepository;

        public MembershipTierAppService(IRepository<MembershipTier, int> membershipTierRepository)
        {
            _membershipTierRepository = membershipTierRepository;
        }

        public async Task<List<MembershipTierDTO>> GetAllMembershipTierAsync()
        {
            var tiers = await _membershipTierRepository.GetAll()
                .AsNoTracking()
                .OrderBy(t => t.MinPoints)
                .ToListAsync();
            return ObjectMapper.Map<List<MembershipTierDTO>>(tiers);
        }

        public async Task CreateMembershipTierAsync(CreateMembershipTierDTO input)
        {
            var tier = ObjectMapper.Map<MembershipTier>(input);
            await _membershipTierRepository.InsertAsync(tier);
        }

        public async Task UpdateMembershipTierAsync(MembershipTierDTO input)
        {
            var tier = await _membershipTierRepository.GetAsync(input.Id);
            ObjectMapper.Map(input, tier);
            await _membershipTierRepository.UpdateAsync(tier);
        }

        public async Task DeleteMembershipTierAsync(int id)
        {
            await _membershipTierRepository.DeleteAsync(id);
        }
    }
}