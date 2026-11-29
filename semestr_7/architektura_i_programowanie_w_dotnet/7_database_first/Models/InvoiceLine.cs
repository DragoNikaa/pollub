using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _7_database_first.Models;

public partial class InvoiceLine
{
    public int InvoiceLineId { get; set; }

    public int InvoiceId { get; set; }

    public int TrackId { get; set; }

    [Display(Name = "Price")]
    [DataType(DataType.Currency)]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;

    public virtual Track Track { get; set; } = null!;
}