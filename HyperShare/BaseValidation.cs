using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare
{
    public abstract class BaseValidation
    {
        public bool IsValid
        {
            get
            {
                var vc = new ValidationContext(this);
                var resualt = new List<ValidationResult>();
                bool valid = Validator.TryValidateObject(this, vc, resualt, true);
                return valid;
            }
        }

        public string ErrorMessage
        {
            get
            {
                var vc = new ValidationContext(this);
                var resualt = new List<ValidationResult>();
                bool valid = Validator.TryValidateObject(this, vc, resualt, true);
                if (valid)
                    return string.Empty;
                else
                    return string.Join(Environment.NewLine, resualt.Select(x => x.ErrorMessage));
            }
        }
    }
}
