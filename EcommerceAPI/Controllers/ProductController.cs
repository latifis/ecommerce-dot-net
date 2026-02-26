using EcommerceBAL.Responses;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.Models;
using EcommerceDAL.Services.Product;
using EcommerceDAL.Services.ProductType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IProductTypeService _productTypeService;
        public ProductController(IProductService productService, IProductTypeService productTypeService)
        {
            _productService = productService;
            _productTypeService = productTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProducts();
            return Ok(BaseResponse<object>.Success(products, "Products Retrieved Successfully"));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound(BaseResponse<object>.Failure("Product Not Found"));
            }

            return Ok(BaseResponse<object>.Success(product, "Product Retrieved Successfully"));
        }

        // hanya admin yang boleh create product
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateUpdateRequest productCreateUpdateRequest)
        {
            var product = await _productService.CreateProduct((string)productCreateUpdateRequest.ProductName, (Guid)productCreateUpdateRequest.ProductTypeId, (decimal)productCreateUpdateRequest.Price);
            return Ok(BaseResponse<object>.Success(product, "Product Created Successfully"));
        }

        // hanya admin yang boleh update product
        [HttpPut]
        [Authorize]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductCreateUpdateRequest productCreateUpdateRequest)
        {
            var product = await _productService.UpdateProduct(id, productCreateUpdateRequest.ProductName, productCreateUpdateRequest.ProductTypeId, productCreateUpdateRequest.Price);
            if (product == null)
            {
                return NotFound(BaseResponse<object>.Failure("Product Not Found"));
            }
            return Ok(BaseResponse<object>.Success(product, "Product Updated Successfully"));
        }

        // hanya admin yang boleh delete product
        [HttpDelete]
        [Authorize]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var result = await _productService.DeleteProduct(id);
            if (!result)
            {
                return NotFound(BaseResponse<object>.Failure("Product Not Found"));
            }
            return Ok(BaseResponse<object>.Success(null, "Product Deleted Successfully"));
        }

        [HttpGet]
        [Route("product-types")]
        public async Task<IActionResult> GetAllProductTypes()
        {
            var productTypes = await _productTypeService.GetAllProductTypes();

            if (productTypes == null || !productTypes.Any())
            {
                return NotFound(BaseResponse<List<MstProductType>>.Failure("No Product Types Found"));
            }

            return Ok(BaseResponse<List<MstProductType>>.Success(productTypes.ToList(), "Product Types Retrieved Successfully"));
        }

    }
}

