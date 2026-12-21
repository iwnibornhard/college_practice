using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class OrderTable
{
    public int Idorder { get; set; }

    public int IdbrokerageAccount { get; set; }

    public int IdtradingPlatformSecurities { get; set; }

    public string OperationType { get; set; } = null!;

    public string OrderType { get; set; } = null!;

    public decimal? Cost { get; set; }

    public int Amount { get; set; }

    public DateTime IssueDateTime { get; set; }

    public string Status { get; set; } = null!;

    public decimal? ReservedFunds { get; set; }

    public virtual ICollection<Deal> Deals { get; set; } = new List<Deal>();

    public virtual BrokerageAccount IdbrokerageAccountNavigation { get; set; } = null!;

    public virtual TradingPlatformSecurity IdtradingPlatformSecuritiesNavigation { get; set; } = null!;
}
