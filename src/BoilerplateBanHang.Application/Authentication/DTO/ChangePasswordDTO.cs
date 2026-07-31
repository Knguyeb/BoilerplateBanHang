using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Authentication.DTO
{
    public class ChangePasswordDTO
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}