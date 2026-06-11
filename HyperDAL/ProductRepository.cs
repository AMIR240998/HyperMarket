using HyperDAL.Entity;
using HyperShare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperDAL
{
    public class ProductRepository
    {
        HyperMarketDbContext db;
        public ProductRepository()
        {
            db = new HyperMarketDbContext();
        }
        public List<ProductDto> GetProduct()
        {
            List<Products> products = new List<Products>();
            products = db.Products.ToList();
            if (products != null)
            {
                List<ProductDto> productsProperty = products.Select(p => new ProductDto
                {
                    SellerId = p.SellerId,
                    Id = p.Id,
                    Title = p.Title,
                    Price = p.Price,
                    Number = p.Number,
                    Picture = p.Picture,
                }).ToList();
                return productsProperty;
            }
            else
                return null;
        }
    }
}
