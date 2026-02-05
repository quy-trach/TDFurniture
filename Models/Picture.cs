using System;
using System.Collections.Generic;

namespace TDFurniture.Models;

public partial class Picture
{
    public int PictureId { get; set; }

    public int? PictureCategoryId { get; set; }

    public string? Code { get; set; }

    public string? Label { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Avatar { get; set; }

    public string? Thumb { get; set; }

    public string? ImageList { get; set; }

    public string? LinkUrl { get; set; }

    public string? LinkTitle { get; set; }

    public int? ViewTime { get; set; }

    public bool? Status { get; set; }

    public int? Position { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? CreateBy { get; set; }

    public virtual Account? CreateByNavigation { get; set; }

    public virtual PictureCategory? PictureCategory { get; set; }
}
