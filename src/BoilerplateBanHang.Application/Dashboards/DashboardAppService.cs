using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Domain.Repositories;
using BoilerplateBanHang.Models;
using Microsoft.EntityFrameworkCore;

namespace BoilerplateBanHang.Dashboards
{
    public class DashboardAppService : ApplicationService
    {
        private readonly IRepository<Order, int> _orderRepository;
        private readonly IRepository<Customer, int> _customerRepository;
        private readonly IRepository<Product, int> _productRepository;

        public DashboardAppService(
            IRepository<Order, int> orderRepository,
            IRepository<Customer, int> customerRepository,
            IRepository<Product, int> productRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
        }

        public async Task<object> GetTotalRevenueAsync()
        {
            var totalRevenue = await _orderRepository.GetAll().SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            return new
            {
                TotalRevenue = totalRevenue,
                FormattedTotalRevenue = totalRevenue.ToString("N0") + " VNĐ"
            };
        }

        public async Task<object> GetGeneralStatisticsAsync()
        {
            var totalOrders = await _orderRepository.CountAsync();
            var totalCustomers = await _customerRepository.CountAsync();
            var totalProducts = await _productRepository.CountAsync();

            return new
            {
                TotalOrders = totalOrders,
                TotalCustomers = totalCustomers,
                TotalProducts = totalProducts
            };
        }

        public async Task<object> GetHighestOrderAsync()
        {
            var highestOrder = await _orderRepository.GetAll()
                .Include(o => o.Customer)
                .OrderByDescending(o => o.TotalAmount)
                .FirstOrDefaultAsync();

            if (highestOrder == null)
            {
                return null;
            }

            return new
            {
                highestOrder.OrderCode,
                CustomerName = highestOrder.Customer != null ? highestOrder.Customer.FullName : "Khách lẻ",
                TotalAmount = highestOrder.TotalAmount,
                FormattedTotalAmount = highestOrder.TotalAmount.ToString("N0") + " VNĐ",
                OrderDate = highestOrder.OrderDate.ToString("dd/MM/yyyy HH:mm")
            };
        }

        public async Task<object> GetRecentOrdersAsync(int count = 5)
        {
            var recentOrders = await _orderRepository.GetAll()
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .Select(o => new {
                    o.OrderCode,
                    CustomerName = o.Customer != null ? o.Customer.FullName : "Khách lẻ",
                    o.TotalAmount,
                    FormattedAmount = o.TotalAmount.ToString("N0") + " VNĐ",
                    OrderDate = o.OrderDate.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();

            return recentOrders;
        }
    }
}