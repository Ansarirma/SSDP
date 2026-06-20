using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Models
{
    public class MenuModels
    {
        public MenuModels()
        {
            SubMenuModels = new List<SubMenuModels>();
        }
        public int Id { get; set; }
        [Required]
        public string MenuName { get; set; }= string.Empty;
        [Required]
        public bool IsActive { get; set; }
        public virtual List<SubMenuModels> SubMenuModels { get; set; }

    }
    public class SubMenuModels
    {
        public int Id { get; set; }
        [Required]
        public string MenuName { get; set; } = string.Empty;
        [Required]
        public bool IsActive { get; set; }
    }
}
