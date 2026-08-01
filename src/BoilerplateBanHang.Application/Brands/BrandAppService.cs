using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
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
            var duplicateBrand = await _brandRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.BrandCode == brandCode && (!excludeId.HasValue || b.Id != excludeId.Value));
            if (duplicateBrand != null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã thương hiệu '{brandCode}' đã tồn tại trong hệ thống (Trùng BrandCode)!");
            }
        }

        public async Task<List<BrandDTO>> GetAllBrandAsync()
        {
            var list = await _brandRepository.GetAll()
                .AsNoTracking()
                .ToListAsync();
            return ObjectMapper.Map<List<BrandDTO>>(list);
        }

        [AbpAuthorize]
        public async Task CreateBrandAsync(CreateBrandDTO input)
        {
            await CheckInputAsync(input.BrandCode);

            var brand = ObjectMapper.Map<Brand>(input);
            await _brandRepository.InsertAsync(brand);
        }

        [AbpAuthorize]
        public async Task UpdateBrandAsync(BrandDTO input)
        {
            await CheckInputAsync(input.BrandCode, input.Id);

            var brand = await _brandRepository.GetAsync(input.Id);
            ObjectMapper.Map(input, brand);
            await _brandRepository.UpdateAsync(brand);
        }

        [AbpAuthorize]
        public async Task DeleteBrandAsync(int id)
        {
            var isBrandInUse = await _productRepository.GetAll().AnyAsync(p => p.BrandId == id);

            if (isBrandInUse)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Thương hiệu này đang có sản phẩm tồn tại trong hệ thống. Vui lòng xóa hết sản phẩm của thương hiệu này trước.");
            }

            await _brandRepository.DeleteAsync(id);
        }

        [AbpAuthorize]
        public async Task<ImportBrandResultDTO> CreateMultipleBrandsAsync(List<CreateBrandDTO> inputList)
        {
            var result = new ImportBrandResultDTO();

            if (inputList == null || !inputList.Any())
            {
                result.Errors.Add(new BrandErrorDetailDTO
                {
                    ErrorCode = "EMPTY_LIST",
                    FieldName = "General",
                    Message = "Danh sách không được trống!"
                });
                return result;
            }

            var duplicateCodeInInput = inputList
                .GroupBy(b => b.BrandCode)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            int index = 0;
            foreach (var input in inputList)
            {
                index++;

                if (duplicateCodeInInput.Contains(input.BrandCode))
                {
                    result.Errors.Add(new BrandErrorDetailDTO
                    {
                        RowIndex = index,
                        FieldName = "BrandCode",
                        ErrorCode = "DUPLICATE_IN_INPUT",
                        Message = $"Mã thương hiệu '{input.BrandCode}' bị lặp lại trong danh sách."
                    });
                }
            }

            if (!result.IsSuccess) return result;

            var codes = inputList.Select(b => b.BrandCode).Distinct().ToList();
            var existingCodes = (await _brandRepository.GetAll()
                .AsNoTracking()
                .Where(b => codes.Contains(b.BrandCode))
                .Select(b => b.BrandCode)
                .ToListAsync())
                .ToHashSet();

            if (existingCodes.Any())
            {
                for (int i = 0; i < inputList.Count; i++)
                {
                    if (existingCodes.Contains(inputList[i].BrandCode))
                    {
                        result.Errors.Add(new BrandErrorDetailDTO
                        {
                            RowIndex = i + 1,
                            FieldName = "BrandCode",
                            ErrorCode = "DUPLICATE_IN_DB",
                            Message = $"Mã thương hiệu '{inputList[i].BrandCode}' đã tồn tại trong hệ thống."
                        });
                    }
                }
                return result;
            }

            var brandsToInsert = ObjectMapper.Map<List<Brand>>(inputList);
            await _brandRepository.InsertRangeAsync(brandsToInsert);

            return result;
        }
    }
}