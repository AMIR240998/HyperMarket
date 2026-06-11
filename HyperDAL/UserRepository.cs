//using HyperDAL.Entity;
//using HyperShare;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HyperDAL
//{
//    public class UserRepository
//    {
//        HyperMarketDbContext db;
//        ErrorsRepository errorsRepository;
//        public UserRepository()
//        {
//            db = new HyperMarketDbContext();
//            errorsRepository = new ErrorsRepository();
//        }
//        public async Task<int> InsertAsync(UserDto property)
//        {
//            using (var tran = db.Database.BeginTransaction())
//            {
//                try
//                {
//                    var data = new Entity.User()
//                    {
//                        FirstName = property.FirstName,
//                        LastName = property.LastName,
//                        Email = property.Email,
//                        UserName = property.UserName,
//                        Password = property.Password,
//                    };
//                    db.Users.Add(data);
//                    await db.SaveChangesAsync();
//                    tran.Commit();

//                    return db.Users.Where(u => u.UserName == property.UserName).Select(u => u.Id).SingleOrDefault();
//                }
//                catch (Exception ex)
//                {
//                    errorsRepository.(ex.Message);
//                    tran.Rollback();
//                    return 0;
//                }
//            }
//        }
//        public int ExistUser(string user, string password)
//        {
//            var res = db.Users.Where(u => u.UserName == user && u.Password == password).Select(u => u.Id).SingleOrDefault();
//            if (res != 0)
//                return res;
//            else
//                return 0;
//        }
//        public bool CheckRetryUsername(string user)
//        {
//            var res = db.Users.Where(u => u.UserName == user).Any();
//            if (res)
//            {
//                return true;
//            }
//            else
//            {
//                return false;
//            }
//        }

//        public List<UserDto> GetUser(int id)
//        {
//            var res = db.Users.Where(u => u.Id == id).ToList();

//            var user = res.Select(u => new UserDto
//            {
//                Id = u.Id,
//                FirstName = u.FirstName,
//                LastName = u.LastName,
//                Email = u.Email,
//                UserName = u.UserName,
//                Password = u.Password,
//            }).ToList();
//            return user;
//        }

//        public bool Delete(int id)
//        {
//            var del = db.Users.Where(u => u.Id == id).SingleOrDefault();
//            db.Users.Remove(del);
//            return true;
//        }
//    }
//}
