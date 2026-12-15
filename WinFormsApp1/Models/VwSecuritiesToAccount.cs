using System;
using System.Collections.Generic;

namespace WinFormsApp1.Models;

public partial class VwSecuritiesToAccount
{
    public string НомерСчета { get; set; } = null!;

    public int КоличествоНаСчету { get; set; }

    public int ПодПродажу { get; set; }

    public decimal СредняяЦенаПокупки { get; set; }

    public string Тикер { get; set; } = null!;

    public string Исин { get; set; } = null!;

    public string Тип { get; set; } = null!;

    public string Эмитент { get; set; } = null!;
}
