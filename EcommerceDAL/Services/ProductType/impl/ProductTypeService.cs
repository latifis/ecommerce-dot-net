using EcommerceDAL.Data;
using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EcommerceDAL.Services.ProductType.impl
{
    public class ProductTypeService : IProductTypeService
    {
        private readonly AppDbContext _context;

        public ProductTypeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MstProductType>> CreateProductTypes(string typeName)
        {
            var newProductType = new MstProductType
            {
                TypeName = typeName
            };

            _context.MstProductTypes.Add(newProductType);
            await _context.SaveChangesAsync();

           return new List<MstProductType> { newProductType };
        }

        public async Task<bool> DeleteProductTypes(Guid id)
        {
            var productType = await _context.MstProductTypes.FindAsync(id);
            if (productType == null)
            {
                return false;
            }
            _context.MstProductTypes.Remove(productType);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MstProductType>> GetAllProductTypes()
        {
            return await _context.MstProductTypes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<MstProductType>?> GetProductTypesById(Guid id)
        {
            var productType = await _context.MstProductTypes
                .Where(pt => pt.ProductTypeId == id)
                .AsNoTracking()
                .ToListAsync();

            if (productType == null || !productType.Any())
            {
                return null;
            }

            return productType;
        }

        public async Task<IEnumerable<MstProductType>?> UpdateProductTypes(Guid id, string typeName)
        {
            var productType = await _context.MstProductTypes.FindAsync(id);
            if (productType == null)
            {
                return null;
            }

            productType.TypeName = typeName;
            //productType.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new List<MstProductType> { productType };
        }
    }
}
