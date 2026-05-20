using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class PunktVidachi
{
    public int Id { get; set; }

    public string Adress { get; set; } = null!;

    public virtual ICollection<Zakaz> Zakazs { get; set; } = new List<Zakaz>();
}
