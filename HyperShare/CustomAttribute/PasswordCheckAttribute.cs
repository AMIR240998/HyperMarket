using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare.CustomAttribute
{
    public class PasswordCheckAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string pas = value as string;
            int numChar = 0;
            if (!(pas == null && pas == ""))
            {
                foreach (char item in pas)
                {
                    numChar++;
                    if (!((item >= 'a' && item <= 'z') || (item >= 'A' && item <= 'Z') || (item >= '0' && item <= '9') || item == '_' || item == '-' || item == '@' || item == '.'))
                    {
                        return new ValidationResult("برای رمز عبور از کاراکتر های معقول استفاده کنید");
                    }
                }
                if (numChar < 4)
                {
                    return new ValidationResult("حداقل کاراکتر رمز عبور باید 4 باشد");
                }
            }
            else
            {
                return new ValidationResult("رمز عبور اجباری است");
            }
            return ValidationResult.Success;
        }
    }
}
