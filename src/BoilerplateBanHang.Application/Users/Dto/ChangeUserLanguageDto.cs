using System.ComponentModel.DataAnnotations;

namespace BoilerplateBanHang.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}