using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SSDP.Common.Helpers
{
    public class UsernameValdiation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            ValidationResult? validationResult = ValidationResult.Success;
            string pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
            string UserName = (string)value!;
            if (string.IsNullOrEmpty(UserName))
            {
                return new ValidationResult("User Name Should not be Empty, Please Provide you Email Address or PLID/HMID");
            }
            else if (UserName.StartsWith("PL", StringComparison.CurrentCultureIgnoreCase))
            {
                validationResult = ValidationResult.Success;
            }
            else if (UserName.StartsWith("HM", StringComparison.CurrentCultureIgnoreCase))
            {
                validationResult = ValidationResult.Success;
            }
            else if (Regex.Match(UserName, pattern).Success)
            {
                validationResult = ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("Please Provide you Email Address or PLID/HMID");
            }
            return validationResult!;
        }
    }
}
