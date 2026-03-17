using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace APIStanki.Models;

public partial class OeeReport
{
    public int Id { get; set; }

    public DateTime ReportDate { get; set; }

    public int? MachineId { get; set; }

    public decimal? AvailabilityPercentage { get; set; }

    public decimal? PerformancePercentage { get; set; }

    public decimal? QualityPercentage { get; set; }

    public decimal? OverallOee { get; set; }
    [JsonIgnore]
    public virtual Machine? Machine { get; set; }
}
