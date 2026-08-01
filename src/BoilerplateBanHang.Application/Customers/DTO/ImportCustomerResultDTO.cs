using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Customers.DTO
{
    public class ImportCustomerResultDTO
    {
        public List<CustomerErrorDetailDTO> Errors { get; set; } = new List<CustomerErrorDetailDTO>();
        public bool IsSuccess => Errors == null || !Errors.Any();
    }

    public class CustomerErrorDetailDTO
    {
        public int? RowIndex { get; set; }
        public string FieldName { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
