using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class EdinicIzmereniya
{
    public int Id { get; set; }

    public string Naimenovanie { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
