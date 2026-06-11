using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperShare
{
    public class ProductDto : BaseValidation
    {
        public int Id { get; set; }
        public int SellerId { get; set; }
        public string Title { get; set; }
        public int Price { get; set; }
        public int Number { get; set; }
        public string Picture { get; set; }
    }
}
