using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class WorkSession
{
    public int Id { get; set; }

    public int? TaskId { get; set; }

    public int? WorkingTimeMin { get; set; }

    public decimal? LoadPercentage { get; set; }

    public int? PartsProduced { get; set; }

    public virtual ICollection<Downtime> Downtimes { get; set; } = new List<Downtime>();

    public virtual Task? Task { get; set; }
}
