using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using BoilerplateBanHang.EntityFrameworkCore;
using BoilerplateBanHang.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace BoilerplateBanHang.Web.Tests
{
    [DependsOn(
        typeof(BoilerplateBanHangWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class BoilerplateBanHangWebTestModule : AbpModule
    {
        public BoilerplateBanHangWebTestModule(BoilerplateBanHangEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(BoilerplateBanHangWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(BoilerplateBanHangWebMvcModule).Assembly);
        }
    }
}