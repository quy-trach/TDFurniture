using System;
using System.Collections.Generic;

namespace TDFurniture.Models;

public partial class ProductCategory
{
    public int ProductCategoryId { get; set; }

    public int? ProductMainCategoryId { get; set; }

    public string? Code { get; set; }

    public string? Label { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Avatar { get; set; }

    public string? Thumb { get; set; }

    public int? ViewTime { get; set; }

    public bool? Status { get; set; }

    public int? Position { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? CreateBy { get; set; }

    public virtual Account? CreateByNavigation { get; set; }

    public virtual ICollection<ProductCategory> InverseProductMainCategory { get; set; } = new List<ProductCategory>();

    public virtual ProductCategory? ProductMainCategory { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
