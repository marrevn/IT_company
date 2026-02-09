using System;
using System.Collections.Generic;

namespace IT_Company.Models;

public partial class UserProject
{
    public int Id { get; set; }

    public int IdProject { get; set; }

    public int IdManager { get; set; }

    public int IdRole { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
