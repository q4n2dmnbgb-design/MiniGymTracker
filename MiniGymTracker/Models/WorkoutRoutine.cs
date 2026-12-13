using SQLite;
namespace MiniGymTracker.Models;

    [Table("WorkoutRoutines")]
public class WorkoutRoutine:BaseEntity
{
    public int UserId{get;set;}
    
    public string WorkoutType{get;set;}
    
    public string WorkoutName{get;set;}

}