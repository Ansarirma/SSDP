using SSDP.Common.Helpers;
using System.ComponentModel.DataAnnotations;

namespace SSDP.Common.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage ="User Name is required")]
        [UsernameValdiation]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string SystemIp { get; set; } = string.Empty;
        [Required]
        public string Browser { get; set; } = string.Empty;

    }
    public class AccessToken
    {
        public string Token { get; set; } = string.Empty;
       public DateTime ExpiryTime { get; set; }
    }
}
