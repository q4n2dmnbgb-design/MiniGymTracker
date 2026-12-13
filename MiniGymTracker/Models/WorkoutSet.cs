namespace MiniGymTracker.Models;
using SQLite;

    [Table("WorkoutSets")]
public class WorkoutSet:BaseEntity
{
        [PrimaryKey, AutoIncrement]
        public int Id{get;set;}
    
        public int ExerciseId { get; set; }
    
        public int SetNumber{get;set;}
    
        public double Weight{get;set;}
    
        public int Reps{get;set;}
}