using System;
using System.Collections.Generic;

namespace MaterialInventoryControlApp.Data;

public partial class MaterialType
{
    public int TypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public decimal? LossPercentage { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
