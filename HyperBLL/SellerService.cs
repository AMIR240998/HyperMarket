using HyperDAL;
using HyperShare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HyperBLL
{
    public class SellerService
    {
        SellerRepository sellerRepository;
        public SellerService()
        {
            sellerRepository = new SellerRepository();
        }
        public OprationResult ExistSeller(string userName,string password)
        {
            var res = sellerRepository.ExistSeller(userName,password);
            if(res >= 1)
            {
                return new OprationResult
                {
                    IsValid = true,
                    Message = OprationMessage.Wellcome
                };
            }
            else
            {
                return new OprationResult
                {
                    IsValid = false,
                    Message = OprationMessage.NotExisitUser
                };
            }
        }
        public OprationResult CheckExistUsername(string userName)
        {
            var res = sellerRepository.CheckExistUsername(userName);
            if(res)
            {
                return new OprationResult
                {
                    IsValid = false,
                    Message = OprationMessage.RepeatUserName
                };
            }
            else
            {
                return new OprationResult
                {
                    IsValid = true,
                    Message = OprationMessage.Insert
                };
            }
        }

        public async Task<OperationResault<int>> InsertAsync(SellerDto property)
        {
            var res = await sellerRepository.InsertAsync(property);
            if(res >= 1)
            {
                return new OperationResault<int>
                {
                    IsValid = true,
                    Message = OprationMessage.Insert,
                    Data = res
                };
            }
            else
            {
                return new OperationResault<int>
                {
                    IsValid = false,
                    Message = OprationMessage.Error,
                    Data = 0,
                };

            }
        }
    }
}
