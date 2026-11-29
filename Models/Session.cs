using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Session
{
    public int Id { get; set; }

    [Required, StringLength(300)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 25)]
    public int Capacity { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime StartDate { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime EndDate { get; set; }

    public int TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
}