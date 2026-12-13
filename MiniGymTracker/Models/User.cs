using SQLite;
namespace MiniGymTracker.Models;

    [Table("Users")]
public class User:BaseEntity
{
    
    
        
        public string Name{get;set;}

        public int Age{get;set;}
    
        public int ExperienceYears{get;set;}
    
        public double BodyWeight{get;set;}
    
        public double TargetWeight{get;set;}
        
        public string Password{get;set;}
        
        public bool IsAdmin{get;set;}
        
        public bool IsBlocked{get;set;}
        
        [Unique]
        public string Email{get;set;}
        
        
        
        
        

}