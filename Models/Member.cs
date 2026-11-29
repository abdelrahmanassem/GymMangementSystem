using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models;

public class Member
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

    // Owned entity - Address
    public Address Address { get; set; } = new();

    [DataType(DataType.Date)]
    public DateTime JoinDate { get; set; } = DateTime.Now;

    public string? PhotoPath { get; set; }

    public ICollection<MemberPlan> MemberPlans { get; set; } = new List<MemberPlan>();
}

[Owned]
public class Address
{
    [StringLength(50)]
    public string BuildingNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string Street { get; set; } = string.Empty;

    [StringLength(50)]
    public string City { get; set; } = string.Empty;
}