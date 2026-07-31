using Abp.Application.Services;
using BoilerplateBanHang.MultiTenancy.Dto;

namespace BoilerplateBanHang.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}

