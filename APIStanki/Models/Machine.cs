using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Machine
{
    public int Id { get; set; }

    public int? BrandId { get; set; }

    public int? YearOfManufacture { get; set; }

    public string? SerialNumber { get; set; }

    public bool? StatusActive { get; set; }

    public decimal? PowerKW { get; set; }

    public string? PhotoPath { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual ICollection<Defect> Defects { get; set; } = new List<Defect>();

    public virtual ICollection<OeeReport> OeeReports { get; set; } = new List<OeeReport>();

    public virtual ICollection<Sensor> Sensors { get; set; } = new List<Sensor>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
