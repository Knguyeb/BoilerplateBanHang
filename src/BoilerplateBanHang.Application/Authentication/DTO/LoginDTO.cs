using System;
using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Authentication.DTO
{
    public class LoginDTO
    {
        [Required]
        public string UserName{ get; set; }

        [Required]
        public string Password { get; set; }
    }
}