using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tier_X_App.DAL.Model;

[Table("customers")]
public class Customer
{
    [Key]
    public Guid id { get; set; }
    [Required, MaxLength(120)]
    public string name { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(254)]
    public string email { get; set; } = string.Empty;
}
