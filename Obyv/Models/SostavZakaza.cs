using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class SostavZakaza
{
    public int NomerZakaza { get; set; }

    public string ArticulTovara { get; set; } = null!;

    public int Kolichestvo { get; set; }

    public virtual Tovar ArticulTovaraNavigation { get; set; } = null!;

    public virtual Zakaz NomerZakazaNavigation { get; set; } = null!;
}
