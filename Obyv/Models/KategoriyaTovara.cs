using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class KategoriyaTovara
{
    public int Id { get; set; }

    public string Kategoriya { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
