using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Part
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Specification { get; set; }

    public string? Material { get; set; }

    public int? StandardTimeMin { get; set; }

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
