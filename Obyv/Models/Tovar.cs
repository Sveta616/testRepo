using System;
using System.Collections.Generic;

namespace Obyv.Models;

public partial class Tovar
{
    public string ArticulTovara { get; set; } = null!;

    public string NaimenovanieTovara { get; set; } = null!;

    public int IdEdinicaIzmereniya { get; set; }

    public int Cena { get; set; }

    public int IdPostavshik { get; set; }

    public int IdProizvoditel { get; set; }

    public int IdKategoriya { get; set; }

    public int Skidka { get; set; }

    public int KolichestvoNaSklade { get; set; }

    public string Opisanie { get; set; } = null!;

    public string? Photo { get; set; }

    public virtual EdinicIzmereniya IdEdinicaIzmereniyaNavigation { get; set; } = null!;

    public virtual KategoriyaTovara IdKategoriyaNavigation { get; set; } = null!;

    public virtual Postavshik IdPostavshikNavigation { get; set; } = null!;

    public virtual Proizvoditel IdProizvoditelNavigation { get; set; } = null!;

    public float FinalPrice => Skidka>0 ? Cena -  Cena * (Skidka / 100f) : Cena;

}
