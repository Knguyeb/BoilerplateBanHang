using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using BoilerplateBanHang.Configuration;

namespace BoilerplateBanHang.Web.Host.Startup
{
    [DependsOn(
       typeof(BoilerplateBanHangWebCoreModule))]
    public class BoilerplateBanHangWebHostModule: AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public BoilerplateBanHangWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BoilerplateBanHangWebHostModule).GetAssembly());
        }
    }
}
