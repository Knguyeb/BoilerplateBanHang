using System.Threading.Tasks;
using Abp.Application.Services;
using BoilerplateBanHang.Sessions.Dto;

namespace BoilerplateBanHang.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
