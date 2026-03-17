using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class Repair
    {
        public int Id { get; set; }

        public int? DefectsId { get; set; }

        public int? RepairTypeId { get; set; }

        public int? StatusId { get; set; }

        public decimal? Cost { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int? TechnicianId { get; set; }

        public virtual Defect Defects { get; set; }

        public virtual RepairType RepairType { get; set; }

        public virtual Status Status { get; set; }

        public virtual Operator Technician { get; set; }

        public double DurationHours { get; set; }
    }
}
