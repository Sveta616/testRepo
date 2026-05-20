using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class StatusZakaza
{
    public int Id { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Zakaz> Zakazs { get; set; } = new List<Zakaz>();
}
