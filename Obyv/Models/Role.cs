using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class Role
{
    public int Id { get; set; }

    public string NazvanieRoli { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
