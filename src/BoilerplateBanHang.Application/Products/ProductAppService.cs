using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Domain.Repositories;
using BoilerplateBanHang.Products.DTO;
using BoilerplateBanHang.Models;
using Microsoft.EntityFrameworkCore;

namespace BoilerplateBanHang.Products
{
    public class ProductAppService : ApplicationService
    {
        private readonly IRepository<Product, int> _productRepository;
        private readonly IRepository<Brand, int> _brandRepository;
        private readonly IRepository<Category, int> _categoryRepository;
        private readonly IRepository<OrderDetail, int> _orderDetailRepository;

        // 1. THÊM CONSTRUCTOR: Để hệ thống bơm dữ liệu vào 3 biến Repository
        public ProductAppService(
            IRepository<Product, int> productRepository,
            IRepository<Brand, int> brandRepository,
            IRepository<Category, int> categoryRepository,
            IRepository<OrderDetail, int> orderDetailRepository)
        {
            _productRepository = productRepository;
            _brandRepository = brandRepository;
            _categoryRepository = categoryRepository;
            _orderDetailRepository = orderDetailRepository;
        }

        private async Task CheckInputAsync(string productCode, decimal price, int stock, int brandId, int categoryId, int? excludeId = null)
        {
            var duplicateProduct = await _productRepository.FirstOrDefaultAsync(p => p.ProductCode == productCode && (!excludeId.HasValue || p.Id != excludeId.Value));
            if (duplicateProduct != null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã sản phẩm '{productCode}' đã tồn tại trong hệ thống (Trùng ProductCode)!");
            }

            if (price <= 0)
            {
                throw new Abp.UI.UserFriendlyException("Giá sản phẩm phải lớn hơn 0!");
            }

            if (stock <= 0)
            {
                throw new Abp.UI.UserFriendlyException("Số lượng sản phẩm phải lớn hơn 0!");
            }

            var brand = await _brandRepository.FirstOrDefaultAsync(b => b.Id == brandId);
            if (brand == null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã thương hiệu '{brandId}' không tồn tại trong hệ thống (Sai mã Brand)!");
            }

            var category = await _categoryRepository.FirstOrDefaultAsync(c => c.Id == categoryId);
            if (category == null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã danh mục '{categoryId}' không tồn tại trong hệ thống (Sai mã Category)!");
            }
        }

        public async Task<List<ProductDTO>> GetAllProductAsync()
        {
            var list = await _productRepository.GetAll()
                .Include(pd => pd.Brand)
                .Include(pd => pd.Category)
                .ToListAsync();

            var dtos = ObjectMapper.Map<List<ProductDTO>>(list);

            // Format giá tiền cho toàn bộ danh sách sản phẩm
            foreach (var dto in dtos)
            {
                dto.FormattedPrice = dto.Price.ToString("N0") + " VNĐ";
            }

            return dtos;
        }

        public async Task<ProductDTO> GetProductAsync(int id)
        {
            var product = await _productRepository.GetAll()
                .Include(pd => pd.Brand).Include(pd => pd.Category)
                .FirstOrDefaultAsync(pd => pd.Id == id);

            var dto = ObjectMapper.Map<ProductDTO>(product);

            // Format giá tiền cho 1 sản phẩm chi tiết
            if (dto != null)
            {
                dto.FormattedPrice = dto.Price.ToString("N0") + " VNĐ";
            }

            return dto;
        }

        public async Task CreateProductAsync(CreateProductDTO input)
        {
            await CheckInputAsync(input.ProductCode, input.Price, input.Stock, input.BrandID, input.CategoryID);

            var product = ObjectMapper.Map<Product>(input);
            await _productRepository.InsertAsync(product);
        }

        public async Task UpdateProductAsync(ProductDTO input)
        {
            await CheckInputAsync(input.ProductCode, input.Price, input.Stock, input.BrandID, input.CategoryID, input.Id);

            var product = await _productRepository.GetAsync(input.Id);
            ObjectMapper.Map(input, product);
            await _productRepository.UpdateAsync(product);
        }

        public async Task DeleteProductAsync(int id)
        {
            var isProductSold = await _orderDetailRepository.GetAll().AnyAsync(od => od.ProductId == id);

            if (isProductSold)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Sản phẩm này đã phát sinh giao dịch và nằm trong hóa đơn của khách hàng.");
            }

            await _productRepository.DeleteAsync(id);
        }

        public async Task<List<ProductDTO>> GetLowStockProductsAsync(int threshold = 10)
        {
            var lowStockProducts = await _productRepository.GetAll()
                .Include(pd => pd.Brand)
                .Include(pd => pd.Category)
                .Where(pd => pd.Stock <= threshold) // Lọc các sản phẩm có tồn kho bằng hoặc thấp hơn mức cảnh báo
                .OrderBy(pd => pd.Stock) // Sắp xếp tăng dần: Sản phẩm nào càng ít hàng (gần 0 nhất) sẽ hiển thị lên đầu
                .ToListAsync();

            var dtos = ObjectMapper.Map<List<ProductDTO>>(lowStockProducts);

            // Format giá tiền cho danh sách sản phẩm sắp hết hàng
            foreach (var dto in dtos)
            {
                dto.FormattedPrice = dto.Price.ToString("N0") + " VNĐ";
            }

            return dtos;
        }

        public async Task CreateMultipleProductsAsync(List<CreateProductDTO> inputList)
        {
            if (inputList == null || !inputList.Any())
            {
                throw new Abp.UI.UserFriendlyException("Danh sách sản phẩm không được rỗng!");
            }

            var duplicateCodeInInput = inputList
                .GroupBy(p => p.ProductCode)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateCodeInInput.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Có mã sản phẩm bị lặp lại trong danh sách gửi lên: {string.Join(", ", duplicateCodeInInput)}");
            }

            foreach (var input in inputList)
            {
                if (input.Price <= 0)
                {
                    throw new Abp.UI.UserFriendlyException($"Sản phẩm '{input.ProductCode}': Giá sản phẩm phải lớn hơn 0!");
                }
                if (input.Stock <= 0)
                {
                    throw new Abp.UI.UserFriendlyException($"Sản phẩm '{input.ProductCode}': Số lượng sản phẩm phải lớn hơn 0!");
                }
            }

            var codes = inputList.Select(p => p.ProductCode).ToList();
            var existingProducts = await _productRepository.GetAllListAsync(p => codes.Contains(p.ProductCode));

            if (existingProducts.Any())
            {
                var existingCodes = string.Join(", ", existingProducts.Select(p => p.ProductCode));
                throw new Abp.UI.UserFriendlyException($"Các mã sản phẩm sau đã tồn tại trong hệ thống: {existingCodes}");
            }

            var brandIds = inputList.Select(p => p.BrandID).Distinct().ToList();
            var categoryIds = inputList.Select(p => p.CategoryID).Distinct().ToList();

            var existingBrands = await _brandRepository.GetAllListAsync(b => brandIds.Contains(b.Id));
            var existingBrandIds = existingBrands.Select(b => b.Id).ToList();
            var invalidBrands = brandIds.Where(id => !existingBrandIds.Contains(id)).ToList();

            if (invalidBrands.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Các mã thương hiệu sau không tồn tại trong hệ thống: {string.Join(", ", invalidBrands)}");
            }

            var existingCategories = await _categoryRepository.GetAllListAsync(c => categoryIds.Contains(c.Id));
            var existingCategoryIds = existingCategories.Select(c => c.Id).ToList();
            var invalidCategories = categoryIds.Where(id => !existingCategoryIds.Contains(id)).ToList();

            if (invalidCategories.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Các mã danh mục sau không tồn tại trong hệ thống: {string.Join(", ", invalidCategories)}");
            }

            foreach (var input in inputList)
            {
                var product = ObjectMapper.Map<Product>(input);
                await _productRepository.InsertAsync(product);
            }
        }
    }
}