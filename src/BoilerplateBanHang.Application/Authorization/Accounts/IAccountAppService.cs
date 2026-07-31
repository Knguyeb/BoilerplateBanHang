using System.Threading.Tasks;
using Abp.Application.Services;
using BoilerplateBanHang.Authorization.Accounts.Dto;

namespace BoilerplateBanHang.Authorization.Accounts
{
    public interface IAccountAppService : IApplicationService
    {
        Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

        Task<RegisterOutput> Register(RegisterInput input);
    }
}
