using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class OeeReport
    {

        public int Id { get; set; }
    
        public DateTime ReportDate { get; set; }
    
        public int MachineId { get; set; }
       
        public decimal AvailabilityPercentage { get; set; }
   
        public decimal PerformancePercentage { get; set; }
    
        public decimal QualityPercentage { get; set; }
     
        public decimal OverallOee { get; set; }

        public virtual Machine Machine { get; set; }
    }
}
