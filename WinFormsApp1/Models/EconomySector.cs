using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class EconomySector
{
    public int IdeconomySector { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<IssuerEconomySector> IssuerEconomySectors { get; set; } = new List<IssuerEconomySector>();
}
