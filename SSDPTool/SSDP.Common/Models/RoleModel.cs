using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Models
{
    public class RoleModel
    {
        
        public int RoleID { get; set; }
        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}
