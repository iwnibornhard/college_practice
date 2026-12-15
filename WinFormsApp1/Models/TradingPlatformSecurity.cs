using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class TradingPlatformSecurity
{
    public int IdtradingPlatformSecurities { get; set; }

    public int IdtradingPlatform { get; set; }

    public int Idsecurities { get; set; }

    public string Ticker { get; set; } = null!;

    public int LotSize { get; set; }

    public string Status { get; set; } = null!;

    public virtual Security IdsecuritiesNavigation { get; set; } = null!;

    public virtual TradingPlatform IdtradingPlatformNavigation { get; set; } = null!;

    public virtual ICollection<OrderTable> OrderTables { get; set; } = new List<OrderTable>();

    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
}
