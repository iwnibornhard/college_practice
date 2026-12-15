using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class Employee
{
    public int Idemployee { get; set; }

    public string SurName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public DateOnly EmployementDate { get; set; }

    public virtual ICollection<BrokerageAccount> BrokerageAccounts { get; set; } = new List<BrokerageAccount>();
}
