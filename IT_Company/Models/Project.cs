using System;
using System.Collections.Generic;

namespace IT_Company.Models;

public partial class Project
{
    public int Id { get; set; }

    public string ProjectName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateOnly DateOfStart { get; set; }

    public int IdUser { get; set; }

    public int? IdStatus { get; set; }

    public virtual StatusesProject StatusesProject { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
}
