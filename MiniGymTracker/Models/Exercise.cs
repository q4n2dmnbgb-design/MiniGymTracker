namespace MiniGymTracker.Models;
using SQLite;

[Table("Exercises")]
public class Exercise
{
        [PrimaryKey, AutoIncrement]
        public int Id{get;set;}
    
        public string Name{get;set;}
    
        public string MuscleGroup{get;set;}
    
        public double RecommendedRestTime{get;set;}
    
        public string VideoInstructions{get;set;}
}