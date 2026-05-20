using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class Zakaz
{
    public int NomerZakaza { get; set; }

    public DateTime DataZakaza { get; set; }

    public int IdAdressPunkta { get; set; }

    public int IdUser { get; set; }

    public int KodDlyaPolucheniya { get; set; }

    public int IdStatus { get; set; }

    public DateTime DataDostavki { get; set; }

    public virtual PunktVidachi IdAdressPunktaNavigation { get; set; } = null!;

    public virtual StatusZakaza IdStatusNavigation { get; set; } = null!;
}
