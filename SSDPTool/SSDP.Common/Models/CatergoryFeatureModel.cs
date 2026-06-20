using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Common.Models
{
    public class CatergoryFeatureModel
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Tower ID is required")]
        public int TowerId { get; set; }
        [Required(ErrorMessage = "Is Active is required")]
        public bool IsActive { get; set; }
    }
}
