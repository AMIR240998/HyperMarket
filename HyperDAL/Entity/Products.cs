using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperDAL.Entity
{
    public class Products
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int SellerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public int Number { get; set; }
        [Required]
        public string Picture { get; set; }
    }
}
