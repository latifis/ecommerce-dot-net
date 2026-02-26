using EcommerceDAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.ProductType
{
    public interface IProductTypeService
    {
        Task<IEnumerable<Models.MstProductType>> GetAllProductTypes();

        Task<IEnumerable<Models.MstProductType>?> GetProductTypesById(Guid id);

        Task<IEnumerable<Models.MstProductType>> CreateProductTypes(string typeName);

        Task<IEnumerable<Models.MstProductType>?> UpdateProductTypes(Guid id, string typeName);

        Task<bool> DeleteProductTypes(Guid id);
    }
}
