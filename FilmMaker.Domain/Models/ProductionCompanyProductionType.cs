using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Domain.Models
{
    public partial class ProductionCompanyProductionType
    {
        public long Id { get; set; }

        public long ProductionCompanyId { get; set; }

        public long ProjectTypeId { get; set; }

        public long? CreatedBy { get; set; }

        public long? UpdatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; }

        public virtual ProductionCompanyProfile ProductionCompany { get; set; } = null!;

        public virtual ProjectType ProjectType { get; set; } = null!;
    }
}
