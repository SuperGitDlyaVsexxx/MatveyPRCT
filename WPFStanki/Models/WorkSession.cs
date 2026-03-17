using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class WorkSession
    {
        public int Id { get; set; }

        public int TaskId { get; set; }

        public int WorkingTimeMin { get; set; }

        public decimal LoadPercentage { get; set; }

        public int PartsProduced { get; set; }
        
        public virtual Task Task { get; set; }
    }
}
