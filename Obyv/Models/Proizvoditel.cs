using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class Proizvoditel
{
    public int Id { get; set; }

    public string Proizvoditel1 { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
