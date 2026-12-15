using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class Issuer
{
    public int Idissuer { get; set; }

    public string Name { get; set; } = null!;

    public string Inn { get; set; } = null!;

    public string Ogrn { get; set; } = null!;

    public DateOnly RegistrationDate { get; set; }

    public virtual ICollection<IssuerEconomySector> IssuerEconomySectors { get; set; } = new List<IssuerEconomySector>();

    public virtual ICollection<Security> Securities { get; set; } = new List<Security>();
}
