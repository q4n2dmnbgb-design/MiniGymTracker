using MiniGymTracker.Models;
using SQLite;

namespace MiniGymTracker.Services;

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Constants.DatabasePath;
    }

    public DatabaseService(string dbPath)
    {
        _dbPath = dbPath;
    }

    // ==========================================
    // Initialization, Clear & Seed
    // ==========================================

    private async Task InitDBAsync()
    {
        if (_database != null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath, Constants.Flags);
        await _database.CreateTableAsync<User>();
        await _database.CreateTableAsync<Exercise>();
        await _database.CreateTableAsync<WorkoutRoutine>();
        await _database.CreateTableAsync<WorkoutSet>();
    }

    public async Task ClearAllDataAsync()
    {
        await InitDBAsync();
        await _database!.DeleteAllAsync<WorkoutSet>();
        await _database.DeleteAllAsync<WorkoutRoutine>();
        await _database.DeleteAllAsync<Exercise>();
        await _database.DeleteAllAsync<User>();
    }

    public async Task SeedSampleDataAsync()
    {
        await InitDBAsync();

        var userCount = await _database!.Table<User>().CountAsync();
        if (userCount > 0)
            return;

        // Sample Admin & Regular User
        var admin = new User
        {
            Name = "Admin User",
            Email = "admin@gymtracker.com",
            Password = "1234",
            Age = 25,
            ExperienceYears = 5,
            BodyWeight = 70,
            TargetWeight = 70,
            IsAdmin = true,
            IsBlocked = false
        };

        var user1 = new User
        {
            Name = "Ayelet",
            Email = "ayelet@gymtracker.com",
            Password = "1234",
            Age = 18,
            ExperienceYears = 2,
            BodyWeight = 60,
            TargetWeight = 58,
            IsAdmin = false,
            IsBlocked = false
        };

        await _database.InsertAsync(admin);
        await _database.InsertAsync(user1);

        // Sample Exercises
        var ex1 = new Exercise { Name = "Bench Press", MuscleGroup = "Chest", RecommendedRestTime = 90 };
        var ex2 = new Exercise { Name = "Squat", MuscleGroup = "Legs", RecommendedRestTime = 120 };
        var ex3 = new Exercise { Name = "Lat Pulldown", MuscleGroup = "Back", RecommendedRestTime = 60 };
        var ex4 = new Exercise { Name = "Bicep Curl", MuscleGroup = "Arms", RecommendedRestTime = 60 };

        await _database.InsertAsync(ex1);
        await _database.InsertAsync(ex2);
        await _database.InsertAsync(ex3);
        await _database.InsertAsync(ex4);

        // Sample Workout Routines
        var routine1 = new WorkoutRoutine { UserId = user1.Id, WorkoutType = "Push", WorkoutName = "Upper Body Push" };
        var routine2 = new WorkoutRoutine { UserId = user1.Id, WorkoutType = "Legs", WorkoutName = "Leg Day" };

        await _database.InsertAsync(routine1);
        await _database.InsertAsync(routine2);

        // Sample Workout Sets
        var sets = new List<WorkoutSet>
        {
            new() { UserId = user1.Id, ExerciseId = ex1.Id, SetNumber = 1, Weight = 40, Reps = 10 },
            new() { UserId = user1.Id, ExerciseId = ex1.Id, SetNumber = 2, Weight = 45, Reps = 8 },
            new() { UserId = user1.Id, ExerciseId = ex2.Id, SetNumber = 1, Weight = 60, Reps = 10 },
            new() { UserId = user1.Id, ExerciseId = ex3.Id, SetNumber = 1, Weight = 35, Reps = 12 }
        };

        foreach (var set in sets)
        {
            await _database.InsertAsync(set);
        }
    }

    // ==========================================
    // CRUD - Users
    // ==========================================

    public async Task<List<User>> GetUsersAsync()
    {
        await InitDBAsync();
        return await _database!.Table<User>().OrderBy(u => u.Name).ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        await InitDBAsync();
        return await _database!.Table<User>().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        await InitDBAsync();
        string normalizedEmail = email.Trim().ToLower();
        return await _database!.Table<User>()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        await InitDBAsync();
        string normalizedEmail = email.Trim().ToLower();
        return await _database!.Table<User>()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail && u.Password == password);
    }

    public async Task<int> SaveUserAsync(User user)
    {
        await InitDBAsync();
        user.Email = user.Email.Trim().ToLower();

        if (user.Id != 0)
            return await _database!.UpdateAsync(user);

        return await _database!.InsertAsync(user);
    }

    public async Task<int> DeleteUserAsync(User user)
    {
        await InitDBAsync();

        // Delete dependent routines and sets first
        var routines = await _database!.Table<WorkoutRoutine>()
            .Where(r => r.UserId == user.Id).ToListAsync();
        foreach (var routine in routines)
            await _database.DeleteAsync(routine);

        var sets = await _database.Table<WorkoutSet>()
            .Where(s => s.UserId == user.Id).ToListAsync();
        foreach (var set in sets)
            await _database.DeleteAsync(set);

        return await _database.DeleteAsync(user);
    }

    // ==========================================
    // CRUD - Exercises
    // ==========================================

    public async Task<List<Exercise>> GetExercisesAsync()
    {
        await InitDBAsync();
        return await _database!.Table<Exercise>().OrderBy(e => e.Name).ToListAsync();
    }

    public async Task<Exercise?> GetExerciseByIdAsync(int id)
    {
        await InitDBAsync();
        return await _database!.Table<Exercise>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<int> SaveExerciseAsync(Exercise exercise)
    {
        await InitDBAsync();
        if (exercise.Id != 0)
            return await _database!.UpdateAsync(exercise);

        return await _database!.InsertAsync(exercise);
    }

    public async Task<int> DeleteExerciseAsync(Exercise exercise)
    {
        await InitDBAsync();

        var sets = await _database!.Table<WorkoutSet>()
            .Where(s => s.ExerciseId == exercise.Id).ToListAsync();
        foreach (var set in sets)
            await _database.DeleteAsync(set);

        return await _database.DeleteAsync(exercise);
    }

    // ==========================================
    // CRUD - WorkoutRoutines
    // ==========================================

    public async Task<List<WorkoutRoutine>> GetWorkoutRoutinesAsync()
    {
        await InitDBAsync();
        return await _database!.Table<WorkoutRoutine>().OrderBy(r => r.WorkoutName).ToListAsync();
    }

    public async Task<List<WorkoutRoutine>> GetWorkoutRoutinesByUserIdAsync(int userId)
    {
        await InitDBAsync();
        return await _database!.Table<WorkoutRoutine>()
            .Where(r => r.UserId == userId)
            .OrderBy(r => r.WorkoutName)
            .ToListAsync();
    }

    public async Task<int> SaveWorkoutRoutineAsync(WorkoutRoutine routine)
    {
        await InitDBAsync();
        if (routine.Id != 0)
            return await _database!.UpdateAsync(routine);

        return await _database!.InsertAsync(routine);
    }

    public async Task<int> DeleteWorkoutRoutineAsync(WorkoutRoutine routine)
    {
        await InitDBAsync();
        return await _database!.DeleteAsync(routine);
    }

    // ==========================================
    // CRUD - WorkoutSets
    // ==========================================

    public async Task<List<WorkoutSet>> GetWorkoutSetsAsync()
    {
        await InitDBAsync();
        return await _database!.Table<WorkoutSet>().ToListAsync();
    }

    public async Task<List<WorkoutSet>> GetWorkoutSetsByUserIdAsync(int userId)
    {
        await InitDBAsync();
        return await _database!.Table<WorkoutSet>()
            .Where(s => s.UserId == userId)
            .ToListAsync();
    }

    public async Task<int> SaveWorkoutSetAsync(WorkoutSet workoutSet)
    {
        await InitDBAsync();
        if (workoutSet.Id != 0)
            return await _database!.UpdateAsync(workoutSet);

        return await _database!.InsertAsync(workoutSet);
    }

    public async Task<int> DeleteWorkoutSetAsync(WorkoutSet workoutSet)
    {
        await InitDBAsync();
        return await _database!.DeleteAsync(workoutSet);
    }

    // ==========================================
    // SQL Aggregations (AVG / SUM)
    // ==========================================

    public async Task<double> GetAverageWeightForExerciseAsync(int userId, int exerciseId)
    {
        await InitDBAsync();
        string query = @"
            SELECT IFNULL(AVG(Weight), 0.0)
            FROM WorkoutSets
            WHERE UserId = ? AND ExerciseId = ?;";

        return await _database!.ExecuteScalarAsync<double>(query, userId, exerciseId);
    }

    public async Task<double> GetTotalVolumeForUserAsync(int userId)
    {
        await InitDBAsync();
        string query = @"
            SELECT IFNULL(SUM(Weight * Reps), 0.0)
            FROM WorkoutSets
            WHERE UserId = ?;";

        return await _database!.ExecuteScalarAsync<double>(query, userId);
    }
}