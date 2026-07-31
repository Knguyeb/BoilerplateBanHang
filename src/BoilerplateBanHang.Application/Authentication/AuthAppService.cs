using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.UI;
using BoilerplateBanHang.Authentication.DTO;
using BoilerplateBanHang.Authorization.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BoilerplateBanHang.Authentication
{
    public class AuthAppService : ApplicationService
    {
        private readonly UserManager _userManager;
        private readonly IConfiguration _configuration;

        public AuthAppService(UserManager userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<bool> RegisterAsync(RegisterDTO input)
        {
            var existingUserByName = await _userManager.FindByNameAsync(input.UserName);
            if (existingUserByName != null)
            {
                throw new UserFriendlyException($"Tên đăng nhập '{input.UserName}' đã tồn tại trong hệ thống!");
            }

            var existingUserByEmail = await _userManager.FindByEmailAsync(input.EmailAddress);
            if (existingUserByEmail != null)
            {
                throw new UserFriendlyException($"Email '{input.EmailAddress}' đã tồn tại trong hệ thống!");
            }

            var user = new User
            {
                TenantId = AbpSession.TenantId,
                Name = input.Name,
                Surname = " ",
                EmailAddress = input.EmailAddress,
                UserName = input.UserName,
                IsActive = true,
            };

            user.SetNormalizedNames();

            var result = await _userManager.CreateAsync(user, input.Password);

            if (!result.Succeeded)
            {
                var errorMessage = result.Errors.First().Description;
                throw new UserFriendlyException("Lỗi đăng ký: " + errorMessage);
            }

            return true;
        }

        public async Task<object> LoginAsync(LoginDTO input)
        {
            var user = await _userManager.FindByNameOrEmailAsync(input.UserName);

            if (user == null)
            {
                throw new UserFriendlyException("Tài khoản hoặc Email không tồn tại");
            }

            var isPasswordCorrect = await _userManager.CheckPasswordAsync(user, input.Password);

            if (!isPasswordCorrect)
            {
                throw new UserFriendlyException("Sai mật khẩu!");
            }

            var tokenHandler = new JwtSecurityTokenHandler();

            var jwtSettings = _configuration.GetSection("Authentication:JwtBearer");
            var securityKey = jwtSettings["SecurityKey"] ?? "BoilerplateBanHang_SuperSecretKey_2026!@#";
            var issuer = jwtSettings["Issuer"] ?? "BoilerplateBanHang";
            var audience = jwtSettings["Audience"] ?? "BoilerplateBanHang";

            var key = Encoding.ASCII.GetBytes(securityKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim("http://aspnetboilerplate.com/identity/claims/userid", user.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(token);

            return new
            {
                AccessToken = accessToken,
                EncryptedAccessToken = accessToken,
                ExpireInSeconds = 86400,
                Message = $"Đăng nhập thành công! Chào mừng {user.Name} quay lại hệ thống."
            };
        }

        public async Task<object> GetCurrentUserAsync()
        {
            if (!AbpSession.UserId.HasValue)
            {
                throw new UserFriendlyException("Hiện tại chưa có người dùng nào đăng nhập hệ thống!");
            }

            var userId = AbpSession.UserId.Value;
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                throw new UserFriendlyException("Không tìm thấy thông tin người dùng trong hệ thống!");
            }

            return new
            {
                user.Id,
                user.UserName,
                user.Name,
                user.EmailAddress,
                TenantId = user.TenantId
            };
        }

        public async Task<string> LogoutAsync()
        {
            if (!AbpSession.UserId.HasValue)
            {
                throw new UserFriendlyException("Bạn chưa đăng nhập để có thể thực hiện đăng xuất!");
            }

            return "Đăng xuất thành công! Vui lòng xóa Token ở phía Client.";
        }

        public async Task<string> ChangePasswordAsync(ChangePasswordDTO input)
        {
            if (!AbpSession.UserId.HasValue)
            {
                throw new UserFriendlyException("Bạn phải đăng nhập để thực hiện chức năng này!");
            } 

            var userId = AbpSession.UserId.Value;
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                throw new UserFriendlyException("Không tìm thấy thông tin người dùng!");
            }

            var isCurrentPasswordCorrect = await _userManager.CheckPasswordAsync(user, input.CurrentPassword);
            if (!isCurrentPasswordCorrect)
            {
                throw new UserFriendlyException("Mật khẩu hiện tại không chính xác! Vui lòng nhập lại.");
            }

            var result = await _userManager.ChangePasswordAsync(user, input.CurrentPassword, input.NewPassword);

            if (!result.Succeeded)
            {
                var errorMessage = result.Errors.First().Description;
                throw new UserFriendlyException("Đổi mật khẩu thất bại: " + errorMessage);
            }

            return "Đổi mật khẩu thành công! Bạn có thể sử dụng mật khẩu mới cho lần đăng nhập sau.";
        }
    }
}