using System.ComponentModel.DataAnnotations;

namespace CustomerApi.Models;

public class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(255)]
    public string? Email { get; set; }

    [Phone]
    [MaxLength(30)]
    public string? PhoneNumber { get; set; }
}
