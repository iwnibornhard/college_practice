using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class TradingPlatform
{
    public int IdtradingPlatform { get; set; }

    public string Name { get; set; } = null!;

    public TimeOnly MarketOpening { get; set; }

    public TimeOnly MarketClosing { get; set; }

    public virtual ICollection<TradingPlatformSecurity> TradingPlatformSecurities { get; set; } = new List<TradingPlatformSecurity>();
}
