//using HyperDAL;
//using HyperShare;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace HyperBLL
//{
//    public class UserService
//    {
//         userRepository;
//        public UserService()
//        {
//            userRepository = new UserRepository();
//        }
//        public async Task<OperationResault<int>> Insert(UserDto userProperty)
//        {
//            var res = await userRepository.InsertAsync(userProperty);
//            if(res != 0)
//            {
//                return new OperationResault<int>()
//                {
//                    Data = res,
//                    IsValid = true,
//                    Message = OprationMessage.Insert,
//                };
//            }
//            else
//            {
//                return new OperationResault<int>()
//                {
//                    IsValid = false,
//                    Message = OprationMessage.Error,
//                };
//            }
//        }
//        public OperationResault<int> ExistUser(string user,string password)
//        {
//            var res = userRepository.ExistUser(user,password);
//            if(res != 0)
//            {
//                return new OperationResault<int>()
//                {
//                    Data = res,
//                    IsValid = true,
//                    Message = OprationMessage.Wellcome,
//                };
//            }
//            else
//            {
//                return new OperationResault<int>()
//                {
//                    IsValid = false,
//                    Message = OprationMessage.NotExisitUser,
//                };
//            }
//        }
//        public OprationResult CheckRetryUsername(string user)
//        {
//            var res = userRepository.CheckRetryUsername(user);
//            if (res)
//            {
//                return new OprationResult()
//                {
//                    IsValid = false,
//                    Message = OprationMessage.RepeatUserName,
//                };
//            }
//            else
//            {
//                return new OprationResult()
//                {
//                    IsValid = true,
//                    Message = "",
//                };
//            }
//        }

//        public OperationResault<List<UserDto>> GetUser(int id)
//        {
//            var res = userRepository.GetUser(id);
//            if(res != null)
//            {
//                return new OperationResault<List<UserDto>>()
//                {
//                    IsValid = true,
//                    Message = "",
//                    Data = res,
//                };
//            }
//            else
//            {
//                return new OperationResault<List<UserDto>>()
//                {
//                    IsValid = false,
//                    Message = OprationMessage.NotExisitUser,
//                };

//            }
//        }

//        public OprationResult Delete(int id)
//        {
//            var res = userRepository.Delete(id);
//            if(res)
//            {
//                return new OprationResult()
//                {
//                    IsValid = true,
//                    Message = OprationMessage.Delete,
//                };
//            }
//            else
//            {
//                return new OprationResult()
//                {
//                    IsValid = false,
//                    Message = "",
//                };
//            }
//        }
//    }
//}
