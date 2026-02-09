using System;
using System.Collections.Generic;

namespace IT_Company.Models;

public partial class StatusesTask
{
    public int Id { get; set; }

    public string StatusTaskName { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
