using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Downtime
{
    public int Id { get; set; }

    public int? SessionId { get; set; }

    public string? Reason { get; set; }

    public int? DurationMin { get; set; }

    public virtual WorkSession? Session { get; set; }
}
