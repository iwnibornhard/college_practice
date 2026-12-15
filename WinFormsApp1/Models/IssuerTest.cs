using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class IssuerTest
{
    public int Idissuer { get; set; }

    public string Name { get; set; } = null!;

    public string Inn { get; set; } = null!;

    public string Ogrn { get; set; } = null!;

    public DateOnly RegistrationDate { get; set; }
}
