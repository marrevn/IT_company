using System;
using System.Collections.Generic;

namespace IT_Company.Models;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int IdPosition { get; set; }

    public string Email { get; set; } = null!;

    public string Pass { get; set; } = null!;

    public virtual Position Position { get; set; } = null!;

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual ICollection<UserProject> UserProjects { get; set; } = new List<UserProject>();
}
