using System;
using System.Collections.Generic;

namespace TDFurniture.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int? ClientId { get; set; }

    public string? Code { get; set; }

    public string? Email { get; set; }

    public string? FullName { get; set; }

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public string? Description { get; set; }

    public bool? OrderStatus { get; set; }

    public bool? ConfirmStatus { get; set; }

    public bool? DeliverStatus { get; set; }

    public bool? ChargeStatus { get; set; }

    public bool? CancelStatus { get; set; }

    public double? Total { get; set; }

    public double? Bonus { get; set; }

    public double? Ship { get; set; }

    public double? Amount { get; set; }

    public DateTime? OrderTime { get; set; }

    public DateTime? ConfirmTime { get; set; }

    public DateTime? DeliverTime { get; set; }

    public DateTime? ChargeTime { get; set; }

    public DateTime? CancelTime { get; set; }

    public virtual Client? Client { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
