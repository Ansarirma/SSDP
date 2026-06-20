using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Models
{
    public class UserModel
    {
        [Required(ErrorMessage ="Email Address is Required")]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string UserName { get; set; } = string.Empty;
        public int EmployeeID { get; set; }
        [Required(ErrorMessage ="Is Active is required")]
        public bool IsActive { get; set; }
    }
}
