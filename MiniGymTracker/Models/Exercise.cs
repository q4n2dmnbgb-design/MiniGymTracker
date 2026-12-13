using SQLite;
namespace MiniGymTracker.Models;

[Table("Exercises")]
public class Exercise:BaseEntity
{
    
        public string Name{get;set;}
    
        public string MuscleGroup{get;set;}
    
        public double RecommendedRestTime{get;set;}
    
}