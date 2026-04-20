using System;
using System.Collections.Generic;

namespace exam.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IdRole { get; set; }

    public string Password { get; set; } = null!;

    public virtual Role IdRoleNavigation { get; set; } = null!;
}
