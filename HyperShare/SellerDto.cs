using HyperShare.CustomAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare
{
    public class SellerDto : BaseValidation
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [EmailCheck]
        public string Email { get; set; }
        [UserNameCheck]
        public string UserName { get; set; }
        [PasswordCheck]
        public string Password { get; set; }

        public enum UserType
        {
          seller,
          Customer
        };
        public UserType user;
    }
}
