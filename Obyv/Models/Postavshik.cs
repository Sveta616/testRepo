using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class Postavshik
{
    public int Id { get; set; }

    public string PostavshikName { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
