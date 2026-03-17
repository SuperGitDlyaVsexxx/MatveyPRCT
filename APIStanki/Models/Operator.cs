using System;
using System.Collections.Generic;

namespace APIStanki.Models;

public partial class Operator
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Patronymic { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int? PostId { get; set; }

    public virtual Post? Post { get; set; }

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
