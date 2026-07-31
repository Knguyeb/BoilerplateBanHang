using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Runtime.Session;
using BoilerplateBanHang.Configuration.Dto;

namespace BoilerplateBanHang.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : BoilerplateBanHangAppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}
