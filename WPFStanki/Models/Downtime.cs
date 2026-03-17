using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class Downtime
    {
        public int Id { get; set; }

        public int SessionId { get; set; }

        public string Reason { get; set; }

        public int DurationMin { get; set; }

        public virtual WorkSession Session { get; set; }
    }
}
