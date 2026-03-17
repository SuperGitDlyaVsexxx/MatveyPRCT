using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class Defect
    {
        public int Id { get; set; }

        public int MachineId { get; set; }

        public string DefectType { get; set; }

        public int Quantity { get; set; }

        public virtual Machine Machine { get; set; }

        public int RepairsCount { get; set; }
    }
}
