using HyperDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperDAL
{
    public class ErrorsRepository
    {
        HyperMarketDbContext db;
        public ErrorsRepository()
        {
            db = new HyperMarketDbContext();
        }
        public void Insert(string message,int userId)
        {
            Errors errors = new Errors()
            {
                Message = message,
                UserId = userId,
            };
            db.Errors.Add(errors);
            db.SaveChanges();
        }
    }
}
