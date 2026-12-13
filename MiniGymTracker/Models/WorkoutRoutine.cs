namespace MiniGymTracker.Models;
using SQLite;

    [Table("WorkoutRoutines")]
public class WorkoutRoutine:BaseEntity
{
        [PrimaryKey, AutoIncrement]
        public int Id{get;set;}
    
        public string WorkoutType{get;set;}
    
        public string WorkoutName{get;set;}

}