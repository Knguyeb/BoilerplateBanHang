using System.Threading.Tasks;
using BoilerplateBanHang.Configuration.Dto;

namespace BoilerplateBanHang.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
