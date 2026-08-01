using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Brands.DTO
{
    public class ImportBrandResultDTO
    {
        public List<BrandErrorDetailDTO> Errors { get; set; } = new List<BrandErrorDetailDTO>();
        public bool IsSuccess => Errors == null || !Errors.Any();
    }

    public class BrandErrorDetailDTO
    {
        public int? RowIndex { get; set; }
        public string FieldName { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
