using HyperDAL.Entity;
using HyperShare;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperDAL
{
    public class HyperMarketDbContext : DbContext
    {
        public HyperMarketDbContext() : base("Data Source=.;Initial Catalog=HyperMarket;Integrated Security=True;Encrypt=False")
        {
            
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Errors> Errors { get; set; }
        public DbSet<Sellers> Sellers { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<MyProducts> MyProducts { get; set; }
    }
}
