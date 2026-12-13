namespace MiniGymTracker.Models;
using SQLite;

public abstract class BaseEntity
{
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
}