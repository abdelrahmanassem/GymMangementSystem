using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Trainer
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(11), RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Invalid Egyptian phone number")]
    public string Phone { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public string Gender { get; set; } = string.Empty;

    public Address Address { get; set; } = new();

    [DataType(DataType.Date)]
    public DateTime HireDate { get; set; } = DateTime.Now;

    [Required]
    public string Specialty { get; set; } = string.Empty;

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}