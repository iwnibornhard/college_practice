using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class BrokerageAccount
{
    public int IdbrokerageAccount { get; set; }

    public int Idclient { get; set; }

    public int Idemployee { get; set; }

    public string AccountNumber { get; set; } = null!;

    public string AccountType { get; set; } = null!;

    public DateOnly RegistrationDate { get; set; }

    public decimal SavingsRub { get; set; }

    public decimal ReservedSavings { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<BrokerageAccountSecurity> BrokerageAccountSecurities { get; set; } = new List<BrokerageAccountSecurity>();

    public virtual Client IdclientNavigation { get; set; } = null!;

    public virtual Employee IdemployeeNavigation { get; set; } = null!;

    public virtual ICollection<OrderTable> OrderTables { get; set; } = new List<OrderTable>();
}
