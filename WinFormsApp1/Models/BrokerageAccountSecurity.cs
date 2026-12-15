using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class BrokerageAccountSecurity
{
    public int IdbrokerageAccountSecurities { get; set; }

    public int IdbrokerageAccount { get; set; }

    public int Idsecurities { get; set; }

    public int Amount { get; set; }

    public int ReservedAmount { get; set; }

    public decimal AvgPriceBought { get; set; }

    public DateTime LastChangeDateTime { get; set; }

    public virtual BrokerageAccount IdbrokerageAccountNavigation { get; set; } = null!;

    public virtual Security IdsecuritiesNavigation { get; set; } = null!;
}
