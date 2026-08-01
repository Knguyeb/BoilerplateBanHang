using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerplateBanHang.Categories.DTO
{
    public class ImportCategoryResultDTO
    {
        public List<CategoryErrorDetailDTO> Errors { get; set; } = new List<CategoryErrorDetailDTO>();
        public bool IsSuccess => Errors == null || !Errors.Any();
    }

    public class CategoryErrorDetailDTO
    {
        public int? RowIndex { get; set; }
        public string FieldName { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
