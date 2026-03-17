using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFStanki.Models
{
    public class Part
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Specification { get; set; }

        public string Material { get; set; }

        public int StandardTimeMin { get; set; }
    }
}
