using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class Dividend
{
    public int Iddividend { get; set; }

    public int Idsecurities { get; set; }

    public decimal PaycheckPerSecurity { get; set; }

    public DateOnly ClosingDate { get; set; }

    public DateOnly Payday { get; set; }

    public virtual Security IdsecuritiesNavigation { get; set; } = null!;
}
