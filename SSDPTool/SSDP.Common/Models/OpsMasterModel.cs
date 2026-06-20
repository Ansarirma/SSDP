using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Models
{
    public class OpsMasterModel
    {
        [Required(ErrorMessage ="Name cannot be empty")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage ="Is Active is required")]
        public bool IsActive { get; set; }
    }

}
