using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using BoilerplateBanHang.Categories.DTO;
using BoilerplateBanHang.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BoilerplateBanHang.Categories
{
    [AbpAuthorize]
    public class CategoryAppService : ApplicationService
    {
        private readonly IRepository<Category, int> _categoryRepository;
        private readonly IRepository<Product, int> _productRepository;

        // Tiêm Repository vào Constructor
        public CategoryAppService(IRepository<Category, int> categoryRepository, IRepository<Product, int> productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        private async Task CheckInputAsync(string categoryCode, int? excludeId = null)
        {
            var duplicateBrand = await _categoryRepository.GetAll()
                .AsNoTracking()
                .OrderBy(c => c.CategoryCode)
                .FirstOrDefaultAsync(c => c.CategoryCode == categoryCode && (!excludeId.HasValue || c.Id != excludeId.Value));
            if (duplicateBrand != null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã danh mục '{categoryCode}' đã tồn tại trong hệ thống (Trùng CategoryCode)!");
            }
        }

        public async Task<List<CategoryDTO>> GetAllCategoryAsync()
        {
            var list = await _categoryRepository.GetAll()
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync();
            return ObjectMapper.Map<List<CategoryDTO>>(list);
        }

        public async Task CreateCategoryAsync(CreateCategoryDTO input)
        {
            await CheckInputAsync(input.CategoryCode);

            var category = ObjectMapper.Map<Category>(input);
            await _categoryRepository.InsertAsync(category);
        }

        public async Task UpdateCategoryAsync(CategoryDTO input)
        {
            await CheckInputAsync(input.CategoryCode, input.Id);

            var category = await _categoryRepository.GetAsync(input.Id);
            ObjectMapper.Map(input, category);
            await _categoryRepository.UpdateAsync(category);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var isCategoryInUse = await _productRepository.GetAll()
                .AsNoTracking()
                .AnyAsync(p => p.CategoryId == id);

            if (isCategoryInUse)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Danh mục này đang có sản phẩm tồn tại trong hệ thống. Vui lòng xóa hết sản phẩm của danh mục này trước.");
            }
            await _categoryRepository.DeleteAsync(id);
        }

        public async Task<ImportCategoryResultDTO> CreateMultipleCategoriesAsync(List<CreateCategoryDTO> inputList)
        {
            var result = new ImportCategoryResultDTO();

            if (inputList == null || !inputList.Any())
            {
                result.Errors.Add(new CategoryErrorDetailDTO
                {
                    ErrorCode = "EMPTY_LIST",
                    FieldName = "General",
                    Message = "Danh sách không được trống!"
                });
                return result;
            }

            var duplicateCodeInInput = inputList
                .GroupBy(c => c.CategoryCode)
                .Where(t => t.Count() > 1)
                .Select(t => t.Key)
                .ToHashSet();

            int index = 0;
            foreach (var input in inputList)
            {
                index++;

                if (duplicateCodeInInput.Contains(input.CategoryCode))
                {
                    result.Errors.Add(new CategoryErrorDetailDTO
                    {
                        RowIndex = index,
                        FieldName = "CategoryCode",
                        ErrorCode = "DUPLICATE_IN_INPUT",
                        Message = $"Mã danh mục '{input.CategoryCode}' bị lặp lại trong danh sách."
                    });
                }
            }

            if (!result.IsSuccess) return result;

            var codes = inputList.Select(c => c.CategoryCode).Distinct().ToList();
            var existingCodes = (await _categoryRepository.GetAll()
                .AsNoTracking()
                .Where(c => codes.Contains(c.CategoryCode))
                .Select(c => c.CategoryCode)
                .ToListAsync())
                .ToHashSet();

            if (existingCodes.Any())
            {
                for (int i = 0; i < inputList.Count; i++)
                {
                    if (existingCodes.Contains(inputList[i].CategoryCode))
                    {
                        result.Errors.Add(new CategoryErrorDetailDTO
                        {
                            RowIndex = i + 1,
                            FieldName = "CategoryCode",
                            ErrorCode = "DUPLICATE_IN_DB",
                            Message = $"Mã danh mục '{inputList[i].CategoryCode}' đã tồn tại trong hệ thống."
                        });
                    }
                }
                return result;
            }

            var categoriesToInsert = ObjectMapper.Map<List<Category>>(inputList);
            await _categoryRepository.InsertRangeAsync(categoriesToInsert);

            return result;
        }

        [HttpPost]
        public async Task DeleteMultipleCategoriesAsync(List<int> ids)
        {
            if (ids == null || !ids.Any()) return;

            var distinctIds = ids.Distinct().ToList();

            // Kiểm tra xem có danh mục nào đang có sản phẩm sử dụng hay không
            var isCategoryInUse = await _productRepository.GetAll()
                .AnyAsync(p => distinctIds.Contains(p.CategoryId));

            if (isCategoryInUse)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Một số danh mục trong danh sách đang có sản phẩm tồn tại.");
            }

            // Xóa hàng loạt trực tiếp thông qua Repository của ABP
            await _categoryRepository.DeleteAsync(c => distinctIds.Contains(c.Id));
        }
    }
}