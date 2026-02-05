using System;
using System.Collections.Generic;

namespace TDFurniture.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public string? Code { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? FullName { get; set; }

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public string? Avatar { get; set; }

    public string? Thumb { get; set; }

    public DateTime? CreateTime { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
