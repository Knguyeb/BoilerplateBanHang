using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Domain.Repositories;
using BoilerplateBanHang.Models;
using BoilerplateBanHang.Orders.DTO;
using Microsoft.EntityFrameworkCore;

namespace BoilerplateBanHang.Orders
{
    public class OrderAppService : ApplicationService
    {
        private readonly IRepository<Order, int> _orderRepository;
        private readonly IRepository<OrderDetail, int> _orderDetailRepository;
        private readonly IRepository<Customer, int> _customerRepository;
        private readonly IRepository<Product, int> _productRepository;
        private readonly IRepository<MembershipTier, int> _membershipTierRepository;

        public OrderAppService(
            IRepository<Order, int> orderRepository,
            IRepository<OrderDetail, int> orderDetailRepository,
            IRepository<Customer, int> customerRepository,
            IRepository<Product, int> productRepository,
            IRepository<MembershipTier, int> membershipTierRepository)
        {
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _membershipTierRepository = membershipTierRepository;
        }

        public async Task<List<OrderDTO>> GetAllOrderAsync()
        {
            var orders = await _orderRepository.GetAllIncluding(o => o.Customer, o => o.OrderDetails)
                .ToListAsync();

            var dtos = ObjectMapper.Map<List<OrderDTO>>(orders);

            for (int i = 0; i < orders.Count; i++)
            {
                // Format tổng tiền của hóa đơn
                dtos[i].FormattedTotalAmount = orders[i].TotalAmount.ToString("N0") + " VNĐ";

                if (orders[i].Customer != null)
                {
                    dtos[i].CustomerName = orders[i].Customer.FullName;
                    dtos[i].CustomerPhone = orders[i].Customer.Phone;
                }

                if (orders[i].OrderDetails != null)
                {
                    foreach (var detailDto in dtos[i].OrderDetails)
                    {
                        var detailEntity = orders[i].OrderDetails.FirstOrDefault(d => d.Id == detailDto.Id);
                        if (detailEntity != null) // Đã gộp check null
                        {
                            // Format giá tiền của từng sản phẩm trong chi tiết
                            detailDto.FormattedUnitPrice = detailEntity.UnitPrice.ToString("N0") + " VNĐ";

                            if (detailEntity.Product != null)
                            {
                                detailDto.ProductName = detailEntity.Product.Name;
                            }
                        }
                    }
                }
            }

            return dtos;
        }

        public async Task CreateOrderAsync(CreateOrderDTO input)
        {
            if (input.Items == null || !input.Items.Any())
            {
                throw new Abp.UI.UserFriendlyException("Đơn hàng phải có ít nhất một sản phẩm!");
            }

            var customer = await _customerRepository.FirstOrDefaultAsync(c => c.Id == input.CustomerId);

            if (customer == null)
            {
                throw new Abp.UI.UserFriendlyException($"Mã khách hàng '{input.CustomerId}' không tồn tại trong hệ thống (Sai mã khách hàng)!");
            }

            decimal calculatedTotalAmount = 0;
            var orderDetailsToInsert = new List<OrderDetail>();

            foreach (var itemDto in input.Items)
            {
                if (itemDto.Quantity <= 0)
                {
                    throw new Abp.UI.UserFriendlyException("Số lượng mua của sản phẩm phải lớn hơn 0!");
                }

                var product = await _productRepository.FirstOrDefaultAsync(itemDto.ProductID);

                if (product == null)
                {
                    throw new Abp.UI.UserFriendlyException($"Mã sản phẩm '{itemDto.ProductID}' không tồn tại trong hệ thống (Sai mã hàng)!");
                }

                if (product.Stock <= 0)
                {
                    throw new Abp.UI.UserFriendlyException($"Sản phẩm '{product.Name}' đã hết hàng!");
                }

                if (product.Stock < itemDto.Quantity)
                {
                    throw new Abp.UI.UserFriendlyException($"Sản phẩm '{product.Name}' không đủ hàng trong kho! (Chỉ còn lại: {product.Stock} sản phẩm)");
                }

                product.Stock -= itemDto.Quantity;
                await _productRepository.UpdateAsync(product);

                decimal lineTotal = itemDto.Quantity * product.Price;
                calculatedTotalAmount += lineTotal;

                orderDetailsToInsert.Add(new OrderDetail
                {
                    ProductId = itemDto.ProductID,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price
                });
            }

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string autoOrderCode = $"HD_{timestamp}_{((long)calculatedTotalAmount)}";

            int pointsEarned = (int)(calculatedTotalAmount / 10000);

            var order = new Order
            {
                OrderCode = autoOrderCode,
                CustomerID = input.CustomerId,
                TotalAmount = calculatedTotalAmount,
                PointsEarned = pointsEarned,
                OrderDate = DateTime.Now
            };

            var orderId = await _orderRepository.InsertAndGetIdAsync(order);

            foreach (var detail in orderDetailsToInsert)
            {
                detail.OrderId = orderId;
                await _orderDetailRepository.InsertAsync(detail);
            }

            if (customer != null)
            {
                customer.RewardPoints += pointsEarned;

                var tiers = await _membershipTierRepository.GetAllListAsync(t => t.MinPoints <= customer.RewardPoints);
                if (tiers.Any())
                {
                    var bestTier = tiers.OrderByDescending(t => t.MinPoints).First();
                    customer.MembershipTierId = bestTier.Id;
                }

                await _customerRepository.UpdateAsync(customer);
            }
        }

        public async Task DeleteOrderAsync(int id)
        {
            var details = await _orderDetailRepository.GetAllListAsync(d => d.OrderId == id);

            foreach (var detail in details)
            {
                await _orderDetailRepository.DeleteAsync(detail);
            }

            await _orderRepository.DeleteAsync(id);
        }

        public async Task<OrderDTO> GetDetailAsync(int id)
        {
            var order = await _orderRepository.GetAll()
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                throw new Abp.UI.UserFriendlyException("Không tìm thấy hóa đơn!");
            }

            var dto = ObjectMapper.Map<OrderDTO>(order);

            // Format tổng tiền của hóa đơn chi tiết
            dto.FormattedTotalAmount = order.TotalAmount.ToString("N0") + " VNĐ";

            if (order.Customer != null)
            {
                dto.CustomerName = order.Customer.FullName;
                dto.CustomerPhone = order.Customer.Phone;
            }

            if (dto.OrderDetails != null)
            {
                foreach (var detailDto in dto.OrderDetails)
                {
                    var detailEntity = order.OrderDetails.FirstOrDefault(d => d.Id == detailDto.Id);

                    if (detailEntity != null) // Đã gộp check null
                    {
                        // Format giá tiền của từng sản phẩm trong chi tiết
                        detailDto.FormattedUnitPrice = detailEntity.UnitPrice.ToString("N0") + " VNĐ";

                        if (detailEntity.Product != null)
                        {
                            detailDto.ProductName = detailEntity.Product.Name;
                        }
                    }
                }
            }

            return dto;
        }
    }
}