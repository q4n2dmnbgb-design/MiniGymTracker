namespace MiniGymTracker.Models;
using SQLite;

    [Table("Users")]
public class User:BaseEntity
{
    
    
        [PrimaryKey, AutoIncrement]
        public int Id{get;set;}
    
    
        public string Name{get;set;}

        public int Age{get;set;}
    
        public int ExperienceYears{get;set;}
    
        public double BodyWeight{get;set;}
    
        public double TargetWeight{get;set;}

}