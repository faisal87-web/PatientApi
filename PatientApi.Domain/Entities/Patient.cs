using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientApi.Domain.Entities
{
    public class Patient
    {
        public string NoInternational { get; set; } = default!; // PK
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Place { get; set; }
        public int? Age { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Height { get; set; }
        public string? AdditionalInfo { get; set; }
    }
}
