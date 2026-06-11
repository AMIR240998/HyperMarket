using HyperShare;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperDAL
{
    public class SellerRepository
    {
        HyperMarketDbContext db;
        SellerDto sellerDto;
        ErrorsRepository errorsRepository;
        public SellerRepository()
        {
            db = new HyperMarketDbContext();
            sellerDto = new SellerDto();
            errorsRepository = new ErrorsRepository();
        }
        public async Task<int> InsertAsync(SellerDto property)
        {
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    var data = new Entity.Sellers()
                    {
                        FirstName = property.FirstName,
                        LastName = property.LastName,
                        Email = property.Email,
                        UserName = property.UserName,
                        Password = property.Password,
                    };
                    db.Sellers.Add(data);
                    await db.SaveChangesAsync();
                    tran.Commit();

                    return db.Sellers.Where(u => u.UserName == property.UserName).Select(u => u.Id).SingleOrDefault();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    return 0;
                }
            }
        }
        public int ExistSeller(string userName,string password)
        {
            var result = db.Sellers.Where(s => s.UserName == userName && s.Password == password).Select(s => s.Id).SingleOrDefault();
            if (result >= 1)
                return result;
            else
                return 0;
        }

        public bool CheckExistUsername(string userName)
        {
            var result = db.Sellers.Where(s => s.UserName == userName).Any();
            return result;
        }
    }
}
