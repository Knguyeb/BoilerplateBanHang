using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace BoilerplateBanHang.Controllers
{
    public abstract class BoilerplateBanHangControllerBase: AbpController
    {
        protected BoilerplateBanHangControllerBase()
        {
            LocalizationSourceName = BoilerplateBanHangConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
