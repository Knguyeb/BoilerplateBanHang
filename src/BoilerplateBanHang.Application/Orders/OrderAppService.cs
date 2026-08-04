using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using BoilerplateBanHang.Models;
using BoilerplateBanHang.Orders.DTO;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Orders
{
    [AbpAuthorize]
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

        // ========== LIST ==========
        public async Task<List<OrderDTO>> GetAllOrderAsync()
        {
            return await _orderRepository.GetAll()
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDTO
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    CustomerName = o.Customer.FullName,
                    TotalAmount = o.TotalAmount
                })
                .ToListAsync();
        }

        // ========== DETAIL ==========
        public async Task<OrderDetailDTO> GetDetailAsync(int id)
        {
            var order = await _orderRepository.GetAll()
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                throw new Abp.UI.UserFriendlyException("Không tìm thấy hóa đơn!");
            }

            return new OrderDetailDTO
            {
                Id = order.Id,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                CustomerName = order.Customer?.FullName,
                CustomerPhone = order.Customer?.Phone,
                CustomerEmail = order.Customer?.Email,
                TotalAmount = order.TotalAmount,
                PointsEarned = order.PointsEarned,
                Items = order.OrderDetails?.Select(d => new OrderItemDTO
                {
                    ProductName = d.Product?.Name,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice
                }).ToList() ?? new List<OrderItemDTO>()
            };
        }

        // ========== CREATE ==========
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

            var productIds = input.Items.Select(x => x.ProductID).Distinct().ToList();
            var products = await _productRepository.GetAll()
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            decimal calculatedTotalAmount = 0;
            var orderDetailsToInsert = new List<OrderDetail>();
            var productsToUpdate = new List<Product>();

            foreach (var itemDto in input.Items)
            {
                if (itemDto.Quantity <= 0)
                {
                    throw new Abp.UI.UserFriendlyException("Số lượng mua của sản phẩm phải lớn hơn 0!");
                }

                if (!products.TryGetValue(itemDto.ProductID, out var product))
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
                productsToUpdate.Add(product);

                decimal lineTotal = itemDto.Quantity * product.Price;
                calculatedTotalAmount += lineTotal;

                orderDetailsToInsert.Add(new OrderDetail
                {
                    ProductId = itemDto.ProductID,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price
                });
            }

            foreach (var product in productsToUpdate)
            {
                await _productRepository.UpdateAsync(product);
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

                var bestTier = await _membershipTierRepository.GetAll()
                    .Where(t => t.MinPoints <= customer.RewardPoints)
                    .OrderByDescending(t => t.MinPoints)
                    .FirstOrDefaultAsync();

                if (bestTier != null)
                {
                    customer.MembershipTierId = bestTier.Id;
                }

                await _customerRepository.UpdateAsync(customer);
            }
        }

        // ========== DELETE ==========
        public async Task DeleteOrderAsync(int id)
        {
            await _orderDetailRepository.DeleteAsync(d => d.OrderId == id);
            await _orderRepository.DeleteAsync(id);
        }

        // ========== EXPORT ==========
        public async Task<ExportOrderOutputDTO> ExportOrdersToExcelAsync()
        {
            var orders = await _orderRepository.GetAll()
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            using (var workbook = new XLWorkbook())
            {
                var wsSummary = workbook.Worksheets.Add("Danh Sách Hóa Đơn");

                wsSummary.Cell("A1").Value = "STT";
                wsSummary.Cell("B1").Value = "Mã Hóa Đơn";
                wsSummary.Cell("C1").Value = "Ngày Tạo";
                wsSummary.Cell("D1").Value = "Tên Khách Hàng";
                wsSummary.Cell("E1").Value = "Số Điện Thoại";
                wsSummary.Cell("F1").Value = "Tổng Tiền (VNĐ)";
                wsSummary.Cell("G1").Value = "Điểm Thưởng";

                var headerRange = wsSummary.Range("A1:G1");
                headerRange.Style.Fill.BackgroundColor = XLColor.Navy;
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Font.Bold = true;

                int rowIdx = 2;
                int stt = 1;

                foreach (var order in orders)
                {
                    wsSummary.Cell(rowIdx, 1).Value = stt++;
                    wsSummary.Cell(rowIdx, 2).Value = order.OrderCode ?? "---";
                    wsSummary.Cell(rowIdx, 3).Value = order.OrderDate.ToString("dd/MM/yyyy HH:mm:ss");
                    wsSummary.Cell(rowIdx, 4).Value = order.Customer?.FullName ?? "---";
                    wsSummary.Cell(rowIdx, 5).Value = order.Customer?.Phone ?? "---";
                    wsSummary.Cell(rowIdx, 6).Value = order.TotalAmount;
                    wsSummary.Cell(rowIdx, 6).Style.NumberFormat.Format = "#,##0";
                    wsSummary.Cell(rowIdx, 7).Value = order.PointsEarned;
                    rowIdx++;
                }
                wsSummary.Columns().AdjustToContents();

                var existingSheetNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Danh Sách Hóa Đơn" };

                foreach (var order in orders)
                {
                    string rawCode = string.IsNullOrWhiteSpace(order.OrderCode) ? $"Order_{order.Id}" : order.OrderCode;
                    string sheetName = rawCode.Replace("/", "-").Replace("\\", "-");
                    if (sheetName.Length > 31) sheetName = sheetName.Substring(0, 31);

                    string uniqueSheetName = sheetName;
                    int counter = 1;
                    while (!existingSheetNames.Add(uniqueSheetName))
                    {
                        string suffix = $"_{counter}";
                        int maxLen = 31 - suffix.Length;
                        string baseName = sheetName.Length > maxLen ? sheetName.Substring(0, maxLen) : sheetName;
                        uniqueSheetName = baseName + suffix;
                        counter++;
                    }

                    var wsDetail = workbook.Worksheets.Add(uniqueSheetName);

                    wsDetail.Cell("A1").Value = "MÃ HÓA ĐƠN:";
                    wsDetail.Cell("B1").Value = order.OrderCode ?? "---";
                    wsDetail.Cell("A2").Value = "KHÁCH HÀNG:";
                    wsDetail.Cell("B2").Value = $"{order.Customer?.FullName} ({order.Customer?.Phone})";
                    wsDetail.Cell("A3").Value = "NGÀY TẠO:";
                    wsDetail.Cell("B3").Value = order.OrderDate.ToString("dd/MM/yyyy HH:mm:ss");

                    wsDetail.Cell("A5").Value = "STT";
                    wsDetail.Cell("B5").Value = "Tên Sản Phẩm";
                    wsDetail.Cell("C5").Value = "Số Lượng";
                    wsDetail.Cell("D5").Value = "Đơn Giá (VNĐ)";
                    wsDetail.Cell("E5").Value = "Thành Tiền (VNĐ)";

                    var detailHeaderRange = wsDetail.Range("A5:E5");
                    detailHeaderRange.Style.Fill.BackgroundColor = XLColor.DarkSlateGray;
                    detailHeaderRange.Style.Font.FontColor = XLColor.White;
                    detailHeaderRange.Style.Font.Bold = true;

                    int detailRowIdx = 6;
                    int detailStt = 1;

                    if (order.OrderDetails != null)
                    {
                        foreach (var detail in order.OrderDetails)
                        {
                            decimal lineTotal = detail.Quantity * detail.UnitPrice;

                            wsDetail.Cell(detailRowIdx, 1).Value = detailStt++;
                            wsDetail.Cell(detailRowIdx, 2).Value = detail.Product?.Name ?? "---";
                            wsDetail.Cell(detailRowIdx, 3).Value = detail.Quantity;
                            wsDetail.Cell(detailRowIdx, 4).Value = detail.UnitPrice;
                            wsDetail.Cell(detailRowIdx, 4).Style.NumberFormat.Format = "#,##0";
                            wsDetail.Cell(detailRowIdx, 5).Value = lineTotal;
                            wsDetail.Cell(detailRowIdx, 5).Style.NumberFormat.Format = "#,##0";

                            detailRowIdx++;
                        }
                    }

                    wsDetail.Cell(detailRowIdx, 4).Value = "TỔNG CỘNG:";
                    wsDetail.Cell(detailRowIdx, 4).Style.Font.Bold = true;
                    wsDetail.Cell(detailRowIdx, 5).Value = order.TotalAmount;
                    wsDetail.Cell(detailRowIdx, 5).Style.Font.Bold = true;
                    wsDetail.Cell(detailRowIdx, 5).Style.NumberFormat.Format = "#,##0";

                    wsDetail.Columns().AdjustToContents();
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return new ExportOrderOutputDTO
                    {
                        FileBytes = stream.ToArray(),
                        FileName = $"DanhSachHoaDon_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
                    };
                }
            }
        }
    }
}