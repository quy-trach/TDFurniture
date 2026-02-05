using System;
using System.Collections.Generic;

namespace TDFurniture.Models;

public partial class Contact
{
    public int ContactId { get; set; }

    public string? Code { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Mobi { get; set; }

    public string? Content { get; set; }

    public string? AttachmentFile { get; set; }

    public bool? Status { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? ApproveBy { get; set; }

    public int? ContactCategoryId { get; set; }

    public virtual Account? ApproveByNavigation { get; set; }

    public virtual ContactCategory? ContactCategory { get; set; }
}
