using HyperDAL;
using HyperShare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HyperBLL
{
    public class ProductService
    {
        ProductRepository productRepository;
        public ProductService()
        {
            productRepository = new ProductRepository();
        }
        public OperationResault<List<ProductDto>> GetProduct()
        {
            var res = productRepository.GetProduct();
            if(res != null)
            {
                return new OperationResault<List<ProductDto>>()
                {
                    Data = res,
                    IsValid = true,
                };
            }
            else
            {
                return new OperationResault<List<ProductDto>>()
                {
                    Data = null,
                    IsValid = false,
                };
            }
        }
    }
}
