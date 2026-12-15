using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class Quotation
{
    public int Idquotation { get; set; }

    public int IdtradingPlatformSecurities { get; set; }

    public DateOnly TradingDate { get; set; }

    public decimal MaxPrice { get; set; }

    public decimal MinPrice { get; set; }

    public decimal OpeningPrice { get; set; }

    public decimal ClosingPrice { get; set; }

    public long VolumeSales { get; set; }

    public virtual TradingPlatformSecurity IdtradingPlatformSecuritiesNavigation { get; set; } = null!;
}
