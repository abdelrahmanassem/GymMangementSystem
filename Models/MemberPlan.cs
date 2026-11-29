using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class MemberPlan
{
    public int Id { get; set; }

    public int MemberId { get; set; }
    public Member? Member { get; set; }

    public int PlanId { get; set; }
    public Plan? Plan { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Now;

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    public string Status => IsActive && EndDate > DateTime.Now ? "Active" : "Expired";
}