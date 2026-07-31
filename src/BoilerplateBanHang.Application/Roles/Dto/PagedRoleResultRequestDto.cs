using Abp.Application.Services.Dto;

namespace BoilerplateBanHang.Roles.Dto
{
    public class PagedRoleResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
    }
}

