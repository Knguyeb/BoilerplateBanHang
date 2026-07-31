using System.Collections.Generic;

namespace BoilerplateBanHang.Authentication.External
{
    public interface IExternalAuthConfiguration
    {
        List<ExternalLoginProviderInfo> Providers { get; }
    }
}
