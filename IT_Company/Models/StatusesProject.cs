using System;
using System.Collections.Generic;

namespace IT_Company.Models;

public partial class StatusesProject
{
    public int Id { get; set; }

    public string StatusProjectName { get; set; } = null!;

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
