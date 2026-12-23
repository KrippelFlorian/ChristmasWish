namespace Core.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using Base.Core.Entities;

public class Letter : EntityObject
{
    public int   ChildId { get; set; }
    public Child Child   { get; set; } = null!;

    public DateTime Date { get; set; }

    [Required, MaxLength(100)]
    public string Location { get; set; } = string.Empty;

    public ICollection<Wish> Wishes { get; set; } = new List<Wish>();

    public string DisplayText => $"{Child?.DisplayName} - {Date:dd.MM.yyyy} ({Location})";
}
