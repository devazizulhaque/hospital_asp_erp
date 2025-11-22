using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class AgGridRequest
    {
        public int StartRow { get; set; }
        public int EndRow { get; set; }

        public List<AgGridSortModel> SortModel { get; set; } = new();
        public Dictionary<string, AgGridFilterModel> FilterModel { get; set; } = new();
    }
}
