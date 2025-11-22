using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class AgGridSortModel
    {
        public string ColId { get; set; } = "";
        public string Sort { get; set; } = ""; // asc or desc
    }
}
