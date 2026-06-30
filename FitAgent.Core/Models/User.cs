namespace FitAgent.Core.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
}