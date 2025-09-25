using System;
using System.Collections.Generic;

namespace AvaloniaTest.Data;

public partial class Item
{
    public int IdItem { get; set; }

    public string? NameItem { get; set; }

    public decimal? Price { get; set; }

    public virtual ICollection<Buscket> Busckets { get; set; } = new List<Buscket>();
}
