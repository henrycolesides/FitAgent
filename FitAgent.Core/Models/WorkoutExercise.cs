namespace FitAgent.Core.Models;

public class WorkoutExercise
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public decimal Weight { get; set; }
    public Workout Workout { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}