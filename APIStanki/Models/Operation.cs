using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Operation
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? PartId { get; set; }

    public string? Description { get; set; }

    public virtual Part? Part { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
