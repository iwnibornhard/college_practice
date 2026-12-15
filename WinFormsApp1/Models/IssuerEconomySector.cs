using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class IssuerEconomySector
{
    public int IdissuerEconomySector { get; set; }

    public int Idissuer { get; set; }

    public int IdeconomySector { get; set; }

    public virtual EconomySector IdeconomySectorNavigation { get; set; } = null!;

    public virtual Issuer IdissuerNavigation { get; set; } = null!;
}
