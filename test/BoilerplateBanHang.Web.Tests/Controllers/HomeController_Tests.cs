using System.Threading.Tasks;
using BoilerplateBanHang.Models.TokenAuth;
using BoilerplateBanHang.Web.Controllers;
using Shouldly;
using Xunit;

namespace BoilerplateBanHang.Web.Tests.Controllers
{
    public class HomeController_Tests: BoilerplateBanHangWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}