using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Plan
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<MemberPlan> MemberPlans { get; set; } = new List<MemberPlan>();
}