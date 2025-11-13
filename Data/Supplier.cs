using System;
using System.Collections.Generic;

namespace MaterialInventoryControlApp.Data;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string Name { get; set; } = null!;

    public string? Type { get; set; }

    public string? Inn { get; set; }

    public int? Rating { get; set; }

    public DateOnly? StartDate { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
