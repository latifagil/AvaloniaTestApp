using System;
using System.Collections.Generic;

namespace AvaloniaTest.Data;

public partial class Buscket
{
    public int IdBusk { get; set; }

    public int? UserId { get; set; }

    public int? ItemId { get; set; }

    public int? Count { get; set; }

    public virtual Item? Item { get; set; }

    public virtual User? User { get; set; }
}
