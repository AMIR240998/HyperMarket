using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare.CustomAttribute
{
    public class UserNameCheckAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string UserName = value as string;
            int numChar = 0;
            if (!(UserName == null && UserName == ""))
            {
                foreach (char item in UserName)
                {
                    numChar++;
                    if (!((item >= 'a' && item <= 'z') || (item >= 'A' && item <= 'Z') || (item >= '0' && item <= '9') || (item == '_' || item == '-' || item == '@' || item == '.')))
                    {
                        return new ValidationResult("برای نام کاربری از کاراکتر های معقول استفاده کنید");
                    }
                }
                if (numChar < 4)
                {
                    return new ValidationResult("حداقل تعداد کاراکتر نام کاربری باید 4 باشد");
                }
            }
            else
            {
                return new ValidationResult("نام کاربری الزامی است");
            }
            return ValidationResult.Success;
        }
    }
}
