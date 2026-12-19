using System.ComponentModel.DataAnnotations;

namespace Tier_X_App.BLL.DTOs;

public class CustomerWriteDto
{
    [Required, MaxLength(120)]
    public string name { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(254)]
    public string email { get; set; } = string.Empty;
}

public class CustomerReadDto
{
    public Guid id { get; set; }
    public string name { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
}
