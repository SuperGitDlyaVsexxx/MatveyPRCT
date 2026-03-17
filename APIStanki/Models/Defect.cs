using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Defect
{
    public int Id { get; set; }

    public int? MachineId { get; set; }

    public string? DefectType { get; set; }

    public int? Quantity { get; set; }

    public virtual Machine? Machine { get; set; }

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();
}
