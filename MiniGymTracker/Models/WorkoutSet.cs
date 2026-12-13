using SQLite;
namespace MiniGymTracker.Models;
    [Table("WorkoutSets")]
public class WorkoutSet:BaseEntity
{
    
    public int UserId{get;set;}
    
    public int ExerciseId { get; set; }
    
    public int SetNumber{get;set;}
    
    public double Weight{get;set;}
    
    public int Reps{get;set;}
}