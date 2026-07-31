using Abp.Authorization;
using BoilerplateBanHang.Authorization.Roles;
using BoilerplateBanHang.Authorization.Users;

namespace BoilerplateBanHang.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
