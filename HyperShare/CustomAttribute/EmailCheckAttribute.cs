using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare.CustomAttribute
{
    public class EmailCheckAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string email = value as string;
            string em = email.ToLower();
            int i = 0;

            foreach (char item in email)
            {
                i++;
            }
            if(em != null && em != "")
            {
                if (em.EndsWith("@gmail.com"))
                {
                    if (i > 400)
                    {
                        return new ValidationResult("تعداد کاراکتر ایمیل بیش از حد مجاز است");
                    }
                }
                else
                {
                    return new ValidationResult("لطفا آخر ایمیل خود @gmail.com اضافه کنید");
                }
            }
            else
            {
                return new ValidationResult("ایمیل اجباری است");
            }

            return ValidationResult.Success;
        }
    }
}
