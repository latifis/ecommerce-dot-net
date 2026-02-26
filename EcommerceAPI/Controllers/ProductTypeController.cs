using EcommerceBAL.Responses;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.Services.ProductType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]
    public class ProductTypeController : ControllerBase
    {
        private readonly IProductTypeService _productTypeService;
        public ProductTypeController(IProductTypeService productTypeService)
        {
            _productTypeService = productTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productTypeService.GetAllProductTypes();
            return Ok(BaseResponse<object>.Success(products, "Products Retrieved Successfully"));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var product = await _productTypeService.GetProductTypesById(id);
            if (product == null)
            {
                return NotFound(BaseResponse<object>.Failure("Product Not Found"));
            }

            return Ok(BaseResponse<object>.Success(product, "Product Retrieved Successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductType([FromBody] ProductTypeCreateUpdateRequest producttypeCreateUpdateRequest)
        {
            var product = await _productTypeService.CreateProductTypes((string)producttypeCreateUpdateRequest.TypeName);
            return Ok(BaseResponse<object>.Success(product, "Product Type Created Successfully"));
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateProductType(Guid id, [FromBody] ProductTypeCreateUpdateRequest productTypeCreateUpdateRequest)
        {
            var product = await _productTypeService.UpdateProductTypes(id, productTypeCreateUpdateRequest.TypeName);
            if (product == null)
            {
                return NotFound(BaseResponse<object>.Failure("Product Type Not Found"));
            }
            return Ok(BaseResponse<object>.Success(product, "Product Type Updated Successfully"));
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteProductType(Guid id)
        {
            var result = await _productTypeService.DeleteProductTypes(id);
            if (!result)
            {
                return NotFound(BaseResponse<object>.Failure("Product Type Not Found"));
            }
            return Ok(BaseResponse<object>.Success(null, "Product Type Deleted Successfully"));
        }
    }
}
