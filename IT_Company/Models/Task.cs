using System;
using System.Collections.Generic;

namespace IT_Company.Models;

public partial class Task
{
    public int Id { get; set; }

    public string NameTask { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int IdStatus { get; set; }

    public int IdPrioritet { get; set; }

    public int IdUser { get; set; }

    public DateOnly DateOfCreate { get; set; }

    public DateOnly DateOfEnd { get; set; }

    public virtual Priority Priority { get; set; } = null!;

    public virtual StatusesTask StatusesTask { get; set; } = null!;

    public virtual UserProject UserProject { get; set; } = null!;
}
