namespace Core.Entities;

using System.ComponentModel.DataAnnotations;

using Base.Core.Entities;

public class Wish : EntityObject
{
    public int    LetterId { get; set; }
    public Letter Letter   { get; set; } = null!;

    [Required, MaxLength(200)]
    public string WishText { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Priority { get; set; } = string.Empty;
}
