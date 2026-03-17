using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class TaskDetailsViewModel
    {
        public Models.Task Task { get; set; }
        public List<WorkSession> WorkSessions { get; set; } 
        public List<Downtime> Downtimes { get; set; } 
    }
}
