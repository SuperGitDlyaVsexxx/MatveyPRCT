using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Sensor
{
    public int Id { get; set; }

    public int? MachineId { get; set; }

    public string SensorType { get; set; } = null!;

    public decimal? NormalMin { get; set; }

    public decimal? NormalMax { get; set; }

    public virtual Machine? Machine { get; set; }
}
