using System;
using System.Collections.Generic;

namespace TDFurniture.Models;

public partial class AccountCategory
{
    public string AccountCategoryId { get; set; } = null!;

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Avatar { get; set; }

    public string? Thumb { get; set; }

    public bool? Status { get; set; }

    public int? Position { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
}
