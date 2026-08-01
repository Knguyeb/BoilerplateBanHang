using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Products.DTO
{
    public class ImportProductResultDTO
    {
        public bool IsSuccess => Errors == null || !Errors.Any();
        public List<ProductErrorDetailDTO> Errors { get; set; } = new();
    }

    public class ProductErrorDetailDTO
    {
        public int RowIndex { get; set; } // Dòng số mấy trong danh sách gửi lên
        public string FieldName { get; set; } // Trường dữ liệu bị lỗi (ProductCode, Price, Stock...)
        public string ErrorCode { get; set; } // Mã lỗi định danh (DUPLICATE_CODE, INVALID_PRICE...)
        public string Message { get; set; } // Thông báo chi tiết
    }
}
