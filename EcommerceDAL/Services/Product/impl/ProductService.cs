using EcommerceBAL.Helpers;
using EcommerceDAL.Data;
using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.Product.impl
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ProductResponse> CreateProduct(string name, Guid productTypeId, decimal price)
        {
            var productTypeEntity = await _context.MstProductTypes
                .FirstOrDefaultAsync(pt => pt.ProductTypeId == productTypeId);
            if (productTypeEntity == null)
                throw new ArgumentException("Invalid product type ID");

            var newProduct = new MstProduct
            {
                ProductName = name,
                Price = price,
                ProductTypeId = productTypeId
            };

            _context.MstProducts.Add(newProduct);
            await _context.SaveChangesAsync();

            return new ProductResponse
            {
                ProductId = newProduct.ProductId,
                ProductName = newProduct.ProductName,
                Price = newProduct.Price,
                ProductTypeName = productTypeEntity.TypeName
            };
        }

        public async Task<bool> DeleteProduct(Guid id)
        {
            var product = await _context.MstProducts.FindAsync(id);
            if (product == null)
            {
                return false;
            }
            _context.MstProducts.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllProducts()
        {
            return await _context.MstProducts
                .Select(u => new ProductResponse
                {
                    ProductId = u.ProductId,
                    ProductName = u.ProductName,
                    Price = u.Price,
                    ProductTypeId = u.ProductTypeId,
                    ProductTypeName = u.ProductType.TypeName
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<MstProductType>> GetAllProductTypes()
        {
            return await _context.MstProductTypes.ToListAsync();
        }

        public async Task<ProductResponse?> GetProductById(Guid id)
        {
            var product = await _context.MstProducts
                .Include(p => p.ProductType)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return null;
            }

            return new ProductResponse
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                ProductTypeId = product.ProductTypeId,
                ProductTypeName = product.ProductType.TypeName,
            };
        }

        public async Task<ProductResponse?> UpdateProduct(Guid id, string name, Guid productTypeId, decimal price)
        {
            var product = await _context.MstProducts.FindAsync(id);
            if (product == null)
            {
                return null;
            }

            var type = await _context.MstProductTypes.FindAsync(productTypeId);
            if (type == null)
            {
                throw new ArgumentException("Invalid product type ID");
            }

            product.ProductName = name;
            product.Price = price;
            product.ProductTypeId = productTypeId;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new ProductResponse
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                ProductTypeId = product.ProductTypeId,
                ProductTypeName = type.TypeName
            };
        }
    }
}
