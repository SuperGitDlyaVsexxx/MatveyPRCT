using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class Task
    {
        public int Id { get; set; }

        public int OperationId { get; set; }

        public int MachineId { get; set; }

        public int OperatorId { get; set; }

        public DateTime? PlannedStart { get; set; }

        public DateTime? PlannedEnd { get; set; }

        public DateTime? ActualStart { get; set; }

        public DateTime? ActualEnd { get; set; }

        public int PlannedQuantity { get; set; }

        public int? ActualQuantity { get; set; }

        public virtual Machine Machine { get; set; }

        public virtual Operation Operation { get; set; }

        public virtual Operator Operator { get; set; }
    }
}
