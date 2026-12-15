using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace WinFormsApp1.Models;

public partial class Client
{
    public int Idclient { get; set; }

    public string ClientType { get; set; } = null!;

    public string? OrganizationName { get; set; }

    public string? SurName { get; set; }

    public string? FirstName { get; set; }

    public string? Patronymic { get; set; }

    public string InvestorType { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateOnly RegistrationDate { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<BrokerageAccount> BrokerageAccounts { get; set; } = new List<BrokerageAccount>();
}
