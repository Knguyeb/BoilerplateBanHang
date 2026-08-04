using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Linq.Extensions;
using BoilerplateBanHang.Customers.DTO;
using BoilerplateBanHang.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Customers
{
    [AbpAuthorize]
    public class CustomerAppService : ApplicationService
    {
        private readonly IRepository<Customer, int> _customerRepository;
        private readonly IRepository<MembershipTier, int> _membershipTierRepository;
        private readonly IRepository<Order, int> _orderRepository;

        public CustomerAppService(
            IRepository<Customer, int> customerRepository,
            IRepository<MembershipTier, int> membershipTierRepository,
            IRepository<Order, int> orderRepository)
        {
            _customerRepository = customerRepository;
            _membershipTierRepository = membershipTierRepository;
            _orderRepository = orderRepository;
        }

        private async Task CheckInputAsync(string phone, string email, int? excludeId = null)
        {
            var duplicatePhone = await _customerRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Phone == phone && (!excludeId.HasValue || c.Id != excludeId.Value));
            if (duplicatePhone != null)
            {
                throw new Abp.UI.UserFriendlyException($"Số điện thoại '{phone}' đã tồn tại trong hệ thống (Trùng số điện thoại)!");
            }

            if (!string.IsNullOrEmpty(email))
            {
                var duplicateEmail = await _customerRepository.GetAll()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Email == email && (!excludeId.HasValue || c.Id != excludeId.Value));
                if (duplicateEmail != null)
                {
                    throw new Abp.UI.UserFriendlyException($"Email '{email}' đã tồn tại trong hệ thống (Trùng Email)!");
                }
            }
        }

        public async Task<List<CustomerDTO>> GetAllAsync(string keyword)
        {
            return await _customerRepository.GetAll()
                .AsNoTracking()
                .WhereIf(!string.IsNullOrEmpty(keyword),
                    c => c.Phone.Contains(keyword) || c.FullName.ToLower().Contains(keyword.ToLower()))
                .OrderByDescending(c => c.RewardPoints)
                .Select(c => new CustomerDTO
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    Phone = c.Phone,
                    RewardPoints = c.RewardPoints,
                    MembershipTierName = c.MembershipTier != null ? c.MembershipTier.Name : string.Empty
                })
                .ToListAsync();
        }

        public async Task CreateAsync(CreateCustomerDTO input)
        {
            await CheckInputAsync(input.Phone, input.Email);

            var customer = ObjectMapper.Map<Customer>(input);
            customer.RewardPoints = 0;
            await UpdateCustomerTierAsync(customer);
            await _customerRepository.InsertAsync(customer);
        }

        public async Task UpdateAsync(UpdateCustomerDTO input)
        {
            await CheckInputAsync(input.Phone, input.Email, input.Id);

            var customer = await _customerRepository.GetAsync(input.Id  );
            customer.FullName = input.FullName;
            customer.Phone = input.Phone;
            customer.Email = input.Email;

            await UpdateCustomerTierAsync(customer);
            await _customerRepository.UpdateAsync(customer);
        }

        public async Task DeleteAsync(int id)
        {
            var hasOrders = await _orderRepository.GetAll()
                .AsNoTracking()
                .AnyAsync(o => o.CustomerID == id);

            if (hasOrders)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Khách hàng này đã phát sinh giao dịch/hóa đơn trong hệ thống.");
            }

            await _customerRepository.DeleteAsync(id);
        }

        private async Task UpdateCustomerTierAsync(Customer customer)
        {
            var bestTier = await _membershipTierRepository.GetAll()
                .AsNoTracking()
                .Where(t => t.MinPoints <= customer.RewardPoints)
                .OrderByDescending(t => t.MinPoints)
                .FirstOrDefaultAsync();

            customer.MembershipTierId = bestTier?.Id;
        }

        public async Task<ImportCustomerResultDTO> CreateMultipleCustomersAsync(List<CreateCustomerDTO> inputList)
        {
            var result = new ImportCustomerResultDTO();

            if (inputList == null || !inputList.Any())
            {
                result.Errors.Add(new CustomerErrorDetailDTO
                {
                    ErrorCode = "EMPTY_LIST",
                    FieldName = "General",
                    Message = "Danh sách không được rỗng!"
                });
                return result;
            }

            var duplicatePhoneInInput = inputList
                .GroupBy(c => c.Phone)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            var duplicateEmailInInput = inputList
                .Where(c => !string.IsNullOrEmpty(c.Email))
                .GroupBy(c => c.Email)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            int index = 0;
            foreach (var input in inputList)
            {
                index++;

                if (duplicatePhoneInInput.Contains(input.Phone))
                {
                    result.Errors.Add(new CustomerErrorDetailDTO
                    {
                        RowIndex = index,
                        FieldName = "Phone",
                        ErrorCode = "DUPLICATE_PHONE_IN_INPUT",
                        Message = $"Số điện thoại '{input.Phone}' bị lặp lại trong danh sách."
                    });
                }

                if (!string.IsNullOrEmpty(input.Email) && duplicateEmailInInput.Contains(input.Email))
                {
                    result.Errors.Add(new CustomerErrorDetailDTO
                    {
                        RowIndex = index,
                        FieldName = "Email",
                        ErrorCode = "DUPLICATE_EMAIL_IN_INPUT",
                        Message = $"Email '{input.Email}' bị lặp lại trong danh sách."
                    });
                }
            }

            if (!result.IsSuccess) return result;

            var phones = inputList.Select(c => c.Phone).Distinct().ToList();
            var emails = inputList.Where(c => !string.IsNullOrEmpty(c.Email)).Select(c => c.Email).Distinct().ToList();

            var existingPhones = (await _customerRepository.GetAll()
                .AsNoTracking()
                .Where(c => phones.Contains(c.Phone))
                .Select(c => c.Phone)
                .ToListAsync())
                .ToHashSet();

            var existingEmails = (await _customerRepository.GetAll()
                .AsNoTracking()
                .Where(c => !string.IsNullOrEmpty(c.Email) && emails.Contains(c.Email))
                .Select(c => c.Email)
                .ToListAsync())
                .ToHashSet();

            if (existingPhones.Any() || existingEmails.Any())
            {
                for (int i = 0; i < inputList.Count; i++)
                {
                    if (existingPhones.Contains(inputList[i].Phone))
                    {
                        result.Errors.Add(new CustomerErrorDetailDTO
                        {
                            RowIndex = i + 1,
                            FieldName = "Phone",
                            ErrorCode = "DUPLICATE_PHONE_IN_DB",
                            Message = $"Số điện thoại '{inputList[i].Phone}' đã tồn tại trong hệ thống."
                        });
                    }

                    if (!string.IsNullOrEmpty(inputList[i].Email) && existingEmails.Contains(inputList[i].Email))
                    {
                        result.Errors.Add(new CustomerErrorDetailDTO
                        {
                            RowIndex = i + 1,
                            FieldName = "Email",
                            ErrorCode = "DUPLICATE_EMAIL_IN_DB",
                            Message = $"Email '{inputList[i].Email}' đã tồn tại trong hệ thống."
                        });
                    }
                }
                return result;
            }

            // Tải trước danh sách hạng thành viên một lần duy nhất để tránh N+1 Query
            var allTiers = await _membershipTierRepository.GetAll()
                .AsNoTracking()
                .OrderByDescending(t => t.MinPoints)
                .ToListAsync();

            var customersToInsert = new List<Customer>();
            foreach (var input in inputList)
            {
                var customer = ObjectMapper.Map<Customer>(input);
                customer.RewardPoints = 0;

                // Xử lý xác định hạng thành viên trên memory dựa vào danh sách đã cache
                var bestTier = allTiers.FirstOrDefault(t => t.MinPoints <= customer.RewardPoints);
                customer.MembershipTierId = bestTier?.Id;

                customersToInsert.Add(customer);
            }

            await _customerRepository.InsertRangeAsync(customersToInsert);

            return result;
        }

        [HttpPost]
        public async Task DeleteMultipleAsync(List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                throw new Abp.UI.UserFriendlyException("Danh sách ID khách hàng cần xóa không được rỗng!");
            }

            var customersWithOrders = await _orderRepository.GetAll()
                .AsNoTracking()
                .Where(o => ids.Contains(o.CustomerID))
                .Select(o => o.CustomerID)
                .Distinct()
                .ToListAsync();

            if (customersWithOrders.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Không thể xóa vì có {customersWithOrders.Count} khách hàng đã phát sinh giao dịch/hóa đơn trong hệ thống.");
            }

            await _customerRepository.DeleteAsync(c => ids.Contains(c.Id));
        }
    }
}