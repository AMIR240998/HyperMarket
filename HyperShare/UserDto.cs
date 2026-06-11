using HyperShare.CustomAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare
{
    public class UserDto : BaseValidation
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int CustomId { get; set; }
        public int SallerId { get; set; }

        public enum UserType
        {
            Seller,
            Customer,
        }
        public static UserType userType;

    }
}
