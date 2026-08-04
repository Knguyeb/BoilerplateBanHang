using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using Abp.UI;
using BoilerplateBanHang.Models;
using BoilerplateBanHang.Products.DTO;
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Products
{
    [AbpAuthorize]
    public class ProductAppService : ApplicationService
    {
        private readonly IRepository<Product, int> _productRepository;
        private readonly IRepository<Brand, int> _brandRepository;
        private readonly IRepository<Category, int> _categoryRepository;
        private readonly IRepository<OrderDetail, int> _orderDetailRepository;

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
            if (price <= 0)
            {
                throw new Abp.UI.UserFriendlyException("Giá sản phẩm phải lớn hơn 0!");
            }

            if (stock <= 0)
            {
                throw new Abp.UI.UserFriendlyException("Số lượng sản phẩm phải lớn hơn 0!");
            }

            // Chạy song song các truy vấn độc lập để tối ưu hiệu suất
            var duplicateProductTask = _productRepository.FirstOrDefaultAsync(p => p.ProductCode == productCode && (!excludeId.HasValue || p.Id != excludeId.Value));
            var brandTask = _brandRepository.FirstOrDefaultAsync(b => b.Id == brandId);
            var categoryTask = _categoryRepository.FirstOrDefaultAsync(c => c.Id == categoryId);

            await Task.WhenAll(duplicateProductTask, brandTask, categoryTask);

            if (await duplicateProductTask != null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã sản phẩm '{productCode}' đã tồn tại trong hệ thống (Trùng ProductCode)!");
            }

            if (await brandTask == null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã thương hiệu '{brandId}' không tồn tại trong hệ thống (Sai mã Brand)!");
            }

            if (await categoryTask == null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã danh mục '{categoryId}' không tồn tại trong hệ thống (Sai mã Category)!");
            }
        }

        public async Task<List<ProductDTO>> GetAllProductAsync()
        {
            return await _productRepository.GetAll()
                .AsNoTracking()
                .OrderBy(x => x.ProductCode)
                .Select(x => new ProductDTO
                {
                    Id = x.Id,
                    ProductCode = x.ProductCode,
                    Name = x.Name,
                    Price = x.Price,
                    Stock = x.Stock
                })
                .ToListAsync();
        }

        public async Task<ProductDetailDTO> GetProductAsync(int id)
        {
            var product = await _productRepository.GetAll()
                .AsNoTracking()
                .Include(pd => pd.Brand).Include(pd => pd.Category)
                .FirstOrDefaultAsync(pd => pd.Id == id);

            return ObjectMapper.Map<ProductDetailDTO>(product);
        }

        public async Task CreateProductAsync(CreateProductDTO input)
        {
            await CheckInputAsync(input.ProductCode, input.Price, input.Stock, input.BrandID, input.CategoryID);

            var product = ObjectMapper.Map<Product>(input);
            await _productRepository.InsertAsync(product);
        }

        public async Task UpdateProductAsync(ProductDetailDTO input)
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

        public async Task<List<ProductDetailDTO>> GetLowStockProductsAsync(int threshold = 10)
        {
            var lowStockProducts = await _productRepository.GetAll()
                .AsNoTracking()
                .Where(x => x.Stock <= threshold)
                .OrderBy(x => x.Stock)
                .Select(x => new ProductDetailDTO
                {
                    ProductCode = x.ProductCode,
                    Name = x.Name,
                    Stock = x.Stock
                })
                .ToListAsync();

            return ObjectMapper.Map<List<ProductDetailDTO>>(lowStockProducts);
        }

        public async Task<ImportProductResultDTO> CreateMultipleProductsAsync(List<CreateProductDTO> inputList)
        {
            var result = new ImportProductResultDTO();

            if (inputList == null || !inputList.Any())
            {
                result.Errors.Add(new ProductErrorDetailDTO
                {
                    RowIndex = 0,
                    FieldName = "General",
                    ErrorCode = "EMPTY_LIST",
                    Message = "Danh sách sản phẩm không được rỗng!"
                });
                return result;
            }

            // 1. Kiểm tra mã sản phẩm bị trùng lặp ngay trong danh sách gửi lên
            var duplicateGroups = inputList
                .Select((item, index) => new { Item = item, RowIndex = index + 1 })
                .GroupBy(x => x.Item.ProductCode)
                .Where(g => g.Count() > 1);

            foreach (var group in duplicateGroups)
            {
                foreach (var entry in group)
                {
                    result.Errors.Add(new ProductErrorDetailDTO
                    {
                        RowIndex = entry.RowIndex,
                        FieldName = "ProductCode",
                        ErrorCode = "DUPLICATE_CODE",
                        Message = $"Mã sản phẩm '{group.Key}' bị trùng lặp trong danh sách."
                    });
                }
            }

            // 2. Kiểm tra giá và số lượng từng dòng
            for (int i = 0; i < inputList.Count; i++)
            {
                var item = inputList[i];
                int rowIndex = i + 1;

                if (item.Price <= 0)
                {
                    result.Errors.Add(new ProductErrorDetailDTO
                    {
                        RowIndex = rowIndex,
                        FieldName = "Price",
                        ErrorCode = "INVALID_PRICE",
                        Message = $"Sản phẩm '{item.ProductCode}': Giá phải lớn hơn 0."
                    });
                }

                if (item.Stock <= 0)
                {
                    result.Errors.Add(new ProductErrorDetailDTO
                    {
                        RowIndex = rowIndex,
                        FieldName = "Stock",
                        ErrorCode = "INVALID_STOCK",
                        Message = $"Sản phẩm '{item.ProductCode}': Số lượng phải lớn hơn 0."
                    });
                }
            }

            var productCodes = inputList.Select(x => x.ProductCode).ToList();
            var brandIds = inputList.Select(x => x.BrandID).Distinct().ToList();
            var categoryIds = inputList.Select(x => x.CategoryID).Distinct().ToList();

            // 3. Truy vấn kiểm tra dữ liệu trong Database (chạy song song)
            var existingProductsTask = _productRepository.GetAll()
                .Where(x => productCodes.Contains(x.ProductCode))
                .Select(x => x.ProductCode)
                .ToListAsync();

            var existingBrandsTask = _brandRepository.GetAll()
                .Where(x => brandIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            var existingCategoriesTask = _categoryRepository.GetAll()
                .Where(x => categoryIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            await Task.WhenAll(existingProductsTask, existingBrandsTask, existingCategoriesTask);

            var existingProducts = await existingProductsTask;
            var existingBrands = await existingBrandsTask;
            var existingCategories = await existingCategoriesTask;

            // Kiểm tra mã sản phẩm đã tồn tại trong DB
            for (int i = 0; i < inputList.Count; i++)
            {
                if (existingProducts.Contains(inputList[i].ProductCode))
                {
                    result.Errors.Add(new ProductErrorDetailDTO
                    {
                        RowIndex = i + 1,
                        FieldName = "ProductCode",
                        ErrorCode = "PRODUCT_EXISTS",
                        Message = $"Mã sản phẩm '{inputList[i].ProductCode}' đã tồn tại trong hệ thống."
                    });
                }
            }

            // Kiểm tra BrandID không hợp lệ
            var invalidBrands = brandIds.Except(existingBrands).ToList();
            if (invalidBrands.Any())
            {
                for (int i = 0; i < inputList.Count; i++)
                {
                    if (invalidBrands.Contains(inputList[i].BrandID))
                    {
                        result.Errors.Add(new ProductErrorDetailDTO
                        {
                            RowIndex = i + 1,
                            FieldName = "BrandID",
                            ErrorCode = "INVALID_BRAND",
                            Message = $"Mã thương hiệu ID '{inputList[i].BrandID}' không tồn tại."
                        });
                    }
                }
            }

            // Kiểm tra CategoryID không hợp lệ
            var invalidCategories = categoryIds.Except(existingCategories).ToList();
            if (invalidCategories.Any())
            {
                for (int i = 0; i < inputList.Count; i++)
                {
                    if (invalidCategories.Contains(inputList[i].CategoryID))
                    {
                        result.Errors.Add(new ProductErrorDetailDTO
                        {
                            RowIndex = i + 1,
                            FieldName = "CategoryID",
                            ErrorCode = "INVALID_CATEGORY",
                            Message = $"Mã danh mục ID '{inputList[i].CategoryID}' không tồn tại."
                        });
                    }
                }
            }

            // Nếu có bất kỳ lỗi nào, trả về danh sách lỗi ngay mà không thực hiện insert
            if (!result.IsSuccess)
            {
                return result;
            }

            // Nếu hợp lệ hoàn toàn, thực hiện thêm mới hàng loạt
            var products = ObjectMapper.Map<List<Product>>(inputList);
            await _productRepository.GetDbContext().BulkInsertAsync(products);

            return result;
        }

        [HttpPost]
        public async Task DeleteMultipleProductsAsync(List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                throw new Abp.UI.UserFriendlyException("Danh sách ID sản phẩm cần xóa không được rỗng!");
            }

            var distinctIds = ids.Distinct().ToList();

            // Kiểm tra xem có sản phẩm nào trong danh sách đã phát sinh giao dịch trong hóa đơn hay chưa
            var productsWithOrders = await _orderDetailRepository.GetAll()
                .Where(od => distinctIds.Contains(od.ProductId))
                .Select(od => od.ProductId)
                .Distinct()
                .ToListAsync();

            if (productsWithOrders.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Không thể xóa vì có {productsWithOrders.Count} sản phẩm đã phát sinh giao dịch trong hóa đơn của khách hàng.");
            }

            // Xóa hàng loạt trực tiếp thông qua Repository của ABP
            await _productRepository.DeleteAsync(p => distinctIds.Contains(p.Id));
        }
    }
}