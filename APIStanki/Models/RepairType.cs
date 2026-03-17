using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class RepairType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();
}
