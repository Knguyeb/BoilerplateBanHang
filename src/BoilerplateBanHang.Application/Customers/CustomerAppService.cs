using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using BoilerplateBanHang.Customers.DTO;
using BoilerplateBanHang.Models;
using Microsoft.EntityFrameworkCore;

namespace BoilerplateBanHang.Customers
{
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
            var duplicatePhone = await _customerRepository.FirstOrDefaultAsync(c => c.Phone == phone && (!excludeId.HasValue || c.Id != excludeId.Value));
            if (duplicatePhone != null)
            {
                throw new Abp.UI.UserFriendlyException($"Số điện thoại '{phone}' đã tồn tại trong hệ thống (Trùng số điện thoại)!");
            }

            if (!string.IsNullOrEmpty(email))
            {
                var duplicateEmail = await _customerRepository.FirstOrDefaultAsync(c => c.Email == email && (!excludeId.HasValue || c.Id != excludeId.Value));
                if (duplicateEmail != null)
                {
                    throw new Abp.UI.UserFriendlyException($"Email '{email}' đã tồn tại trong hệ thống (Trùng Email)!");
                }
            }
        }

        public async Task<List<CustomerDTO>> GetAllAsync(string keyword)
        {
            var query = _customerRepository.GetAllIncluding(c => c.MembershipTier)
                .WhereIf(!string.IsNullOrEmpty(keyword),
                    c => c.Phone.Contains(keyword) || c.FullName.ToLower().Contains(keyword.ToLower()));

            var customers = await query.ToListAsync();
            var dtos = ObjectMapper.Map<List<CustomerDTO>>(customers);

            for (int i = 0; i < customers.Count; i++)
            {
                if (customers[i].MembershipTier != null)
                {
                    dtos[i].MembershipTierName = customers[i].MembershipTier.Name;
                }
            }

            return dtos;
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
            var hasOrders = await _orderRepository.GetAll().AnyAsync(o => o.CustomerID == id);

            if (hasOrders)
            {
                throw new Abp.UI.UserFriendlyException("Không thể xóa! Khách hàng này đã phát sinh giao dịch/hóa đơn trong hệ thống.");
            }

            await _customerRepository.DeleteAsync(id);
        }

        private async Task UpdateCustomerTierAsync(Customer customer)
        {
            var tiers = await _membershipTierRepository.GetAllListAsync(t => t.MinPoints <= customer.RewardPoints);

            if (tiers.Any())
            {
                var bestTier = tiers.OrderByDescending(t => t.MinPoints).First();
                customer.MembershipTierId = bestTier.Id;
            }
            else
            {
                customer.MembershipTierId = null;
            }
        }

        public async Task CreateMultipleCustomersAsync(List<CreateCustomerDTO> inputList)
        {
            if (inputList == null | !inputList.Any())
            {
                throw new Abp.UI.UserFriendlyException("Danh sách không được rỗng!");
            }

            var duplicatePhoneInInput = inputList
                .GroupBy(c => c.Phone)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatePhoneInInput.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Có số điện thoại bị lặp lại trong danh sách gửi lên: {string.Join(", ", duplicatePhoneInInput)}");
            }

            var duplicateEmailInInput = inputList
                .Where(c => !string.IsNullOrEmpty(c.Email))
                .GroupBy(c => c.Email)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateEmailInInput.Any())
            {
                throw new Abp.UI.UserFriendlyException($"Có email bị lặp lại trong danh sách gửi lên: {string.Join(", ", duplicateEmailInInput)}");
            }

            var phones = inputList.Select(c => c.Phone).ToList();
            var emails = inputList.Where(c => !string.IsNullOrEmpty(c.Email)).Select(c => c.Email).ToList();

            var duplicateMessages = new List<string>();

            var existingByPhone = await _customerRepository.GetAllListAsync(c => phones.Contains(c.Phone));
            if (existingByPhone.Any())
            {
                var matchedPhones = string.Join(", ", existingByPhone.Select(c => c.Phone));
                duplicateMessages.Add($"Số điện thoại đã tồn tại: {matchedPhones}");
            }

            var existingByEmail = await _customerRepository.GetAllListAsync(c => !string.IsNullOrEmpty(c.Email) && emails.Contains(c.Email));
            if (existingByEmail.Any())
            {
                var matchedEmails = string.Join(", ", existingByEmail.Select(c => c.Email));
                duplicateMessages.Add($"Email đã tồn tại: {matchedEmails}");
            }

            if (duplicateMessages.Any())
            {
                throw new Abp.UI.UserFriendlyException(string.Join(" | ", duplicateMessages));
            }

            foreach (var input in inputList)
            {
                var customer = ObjectMapper.Map<Customer>(input);
                customer.RewardPoints = 0;
                await UpdateCustomerTierAsync(customer);
                await _customerRepository.InsertAsync(customer);
            }
        }
    }
}