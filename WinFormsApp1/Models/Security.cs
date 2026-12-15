using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class Security
{
    public int Idsecurities { get; set; }

    public int Idissuer { get; set; }

    public string Isin { get; set; } = null!;

    public string SecurityType { get; set; } = null!;

    public virtual ICollection<BrokerageAccountSecurity> BrokerageAccountSecurities { get; set; } = new List<BrokerageAccountSecurity>();

    public virtual ICollection<Dividend> Dividends { get; set; } = new List<Dividend>();

    public virtual Issuer IdissuerNavigation { get; set; } = null!;

    public virtual ICollection<TradingPlatformSecurity> TradingPlatformSecurities { get; set; } = new List<TradingPlatformSecurity>();
}
