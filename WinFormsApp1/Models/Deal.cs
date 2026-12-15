using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class Deal
{
    public int Iddeal { get; set; }

    public int Idorder { get; set; }

    public decimal CostPerSecurity { get; set; }

    public int Amount { get; set; }

    public decimal Fees { get; set; }

    public DateTime ComplitionDate { get; set; }

    public virtual OrderTable IdorderNavigation { get; set; } = null!;
}
