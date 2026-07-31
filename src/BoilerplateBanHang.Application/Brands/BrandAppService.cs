using Abp.Application.Services;
using Abp.Domain.Repositories;
using BoilerplateBanHang.Brands.DTO;
using BoilerplateBanHang.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Brands
{
    public class BrandAppService : ApplicationService
    {
        private readonly IRepository<Brand, int> _brandRepository;
        private readonly IRepository<Product, int> _productRepository;

        public BrandAppService(IRepository<Brand, int> brandRepository, IRepository<Product, int> productRepository)
        {
            _brandRepository = brandRepository;
            _productRepository = productRepository;
        }

        private async Task CheckInputAsync(string brandCode, int? excludeId = null)
        {
            var duplicateBrand = await _brandRepository.FirstOrDefaultAsync(b => b.BrandCode == brandCode && (!excludeId.HasValue || b.Id != excludeId.Value));
            if (duplicateBrand != null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã thương hiệu '{brandCode}' đã tồn tại trong hệ thống (Trùng BrandCode)!");
            }
        }

        public async Task<List<BrandDTO>> GetAllBrandAsync()
        {
            var list = await _brandRepository.GetAllListAsync();
            return ObjectMapper.Map<List<BrandDTO>>(list);
        }

        public async Task CreateBrandAsync(CreateBrandDTO input)
        {
            await CheckInputAsync(input.BrandCode);

            var brand = ObjectMapper.Map<Brand>(input);
            await _brandRepository.InsertAsync(brand);
        }

        public async Task UpdateBrandAsync(BrandDTO input)
        {
            await CheckInputAsync(input.BrandCode, input.Id);

            var brand = await _brandRepository.GetAsync(input.Id);
            ObjectMapper.Map(input, brand);
            await _brandRepository.UpdateAsync(brand);
        }

        public async Task DeleteBrandAsync(int id)
        {
            var isBrandInUse = await _productRepository.GetAll().AnyAsync(p => p.BrandId == id);

            if (isBrandInUse)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Thương hiệu này đang có sản phẩm tồn tại trong hệ thống. Vui lòng xóa hết sản phẩm của thương hiệu này trước.");
            }

            await _brandRepository.DeleteAsync(id);
        }

        public async Task CreateMultipleBrandsAsync(List<CreateBrandDTO> inputList)
        {
            if (inputList == null | !inputList.Any())
            {
                throw new Abp.UI.UserFriendlyException("Danh sách không được trống!");
            }

            var duplicateInInput = inputList
                .GroupBy(b => b.BrandCode)
                .Where(g => g.Count() > 1)
                .Select(g =>g.Key)
                .ToList();

            if (duplicateInInput.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Có mã thương hiệu bị lặp lại trong danh sách gửi lên: {string.Join(", ", duplicateInInput)}");
            }

            var codes = inputList.Select(b => b.BrandCode).ToList();
            var existingCode= await _brandRepository.GetAllListAsync(b => codes.Contains(b.BrandCode));

            if (existingCode.Any())
            {
                var existingCodes = string.Join(", ", existingCode.Select(b => b.BrandCode));
                throw new Abp.UI.UserFriendlyException($"Các mã thương hiệu sau đã tồn tại trong hệ thống: {existingCodes}");
            }

            foreach (var input in inputList)
            {
                var brand = ObjectMapper.Map<Brand>(input);
                await _brandRepository.InsertAsync(brand);
            }
        }
    }
}