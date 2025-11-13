using System;
using System.Collections.Generic;

namespace MaterialInventoryControlApp.Data;

public partial class Material
{
    public int MaterialId { get; set; }

    public string Name { get; set; } = null!;

    public int TypeId { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal StockQuantity { get; set; }

    public decimal MinStockQuantity { get; set; }

    public decimal PackagingQuantity { get; set; }

    public string UnitOfMeasure { get; set; } = null!;

    public virtual MaterialType Type { get; set; } = null!;

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
