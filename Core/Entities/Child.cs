namespace Core.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using Base.Core.Entities;

public class Child : EntityObject
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    public int Age { get; set; }

    [Required, MaxLength(10)]
    public string Gender { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    public ICollection<Letter> Letters { get; set; } = new List<Letter>();

    public string DisplayName => $"{FirstName} {LastName}";
}
