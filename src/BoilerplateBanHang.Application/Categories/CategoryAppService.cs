using Abp.Application.Services;
using Abp.Domain.Repositories;
using BoilerplateBanHang.Categories.DTO;
using BoilerplateBanHang.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BoilerplateBanHang.Categories
{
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
            var duplicateBrand = await _categoryRepository.FirstOrDefaultAsync(c => c.CategoryCode == categoryCode && (!excludeId.HasValue || c.Id != excludeId.Value));
            if (duplicateBrand != null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã danh mục'{categoryCode}' đã tồn tại trong hệ thống (Trùng CategoryCode)!");
            }
        }

        public async Task<List<CategoryDTO>> GetAllCategoryAsync()
        {
            var list = await _categoryRepository.GetAllListAsync();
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
            var isCategoryInUse = await _productRepository.GetAll().AnyAsync(p => p.BrandId == id);

            if (isCategoryInUse)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Danh mục này đang có sản phẩm tồn tại trong hệ thống. Vui lòng xóa hết sản phẩm của danh mục này trước.");
            } 
            await _categoryRepository.DeleteAsync(id);
        }

        public async Task CreateMultipleCategoriesAsync(List<CreateCategoryDTO> inputList)
        {
            if (inputList == null | !inputList.Any())
            {
                throw new Abp.UI.UserFriendlyException("Danh sách không được trống!");
            }

            var duplicateInInput = inputList
                .GroupBy(c => c.CategoryCode)
                .Where(t => t.Count() > 1)
                .Select(t => t.Key)
                .ToList();

            if (duplicateInInput.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Có mã danh mục bị lặp lại trong danh sách gửi lên: {string.Join(", ", duplicateInInput)}");
            }

            var codes = inputList.Select(c => c.CategoryCode).ToList();
            var existingCode = await _categoryRepository.GetAllListAsync(c => codes.Contains(c.CategoryCode));

            if (existingCode.Any())
            {
                var existingCodes = string.Join(", ", existingCode.Select(c => c.CategoryCode));
                throw new Abp.UI.UserFriendlyException($"Các mã danh mục sau đã tồn tại trong hệ thống: {existingCodes}");
            }

            foreach (var input in inputList)
            {
                var categories = ObjectMapper.Map<Category>(input);
                await _categoryRepository.InsertAsync(categories);
            }
        }
    }
}