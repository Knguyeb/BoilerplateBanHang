using System;
using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Authentication.DTO
{
    public class RegisterDTO
    {
        [Required]
        [StringLength(64)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string EmailAddress { get; set; }

        [Required]
        [StringLength(256)]
        public string UserName { get; set; }

        [Required]
        [StringLength(128)]
        public string Password { get; set; }
    }
}