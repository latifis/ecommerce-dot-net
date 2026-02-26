using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.Product
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponse>> GetAllProducts();

        Task<ProductResponse?> GetProductById(Guid id);

        Task<ProductResponse> CreateProduct(string name, Guid productType, decimal price);

        Task<ProductResponse?> UpdateProduct(Guid id, string name, Guid productType, decimal price);

        Task<bool> DeleteProduct(Guid id);

        Task<IEnumerable<MstProductType>> GetAllProductTypes();
    }
}
