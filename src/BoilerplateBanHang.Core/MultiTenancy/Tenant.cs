using Abp.MultiTenancy;
using BoilerplateBanHang.Authorization.Users;

namespace BoilerplateBanHang.MultiTenancy
{
    public class Tenant : AbpTenant<User>
    {
        public Tenant()
        {            
        }

        public Tenant(string tenancyName, string name)
            : base(tenancyName, name)
        {
        }
    }
}
