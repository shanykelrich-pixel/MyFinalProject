
using SQLite;
using MyWay.Models;

namespace MyWay.Services
{
    public class SQLiteDatabaseService : IDatabaseService
    {
        private readonly SQLiteAsyncConnection _database;
        public SQLiteDatabaseService()
        {
            _database = new SQLiteAsyncConnection(Constants.DatabasePath);
        }

        public async Task<int> AddGoalAsync(Goal goal)
        {
            return await _database.InsertAsync(goal);
        }

        public async Task<List<Goal>> GetGoalsByUserAsync(int userId)
        {
            return await _database.Table<Goal>()
                .Where(g => g.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> UpdateGoalAsync(Goal goal)
        {
            return await _database.UpdateAsync(goal);
        }

        public async Task<int> DeleteGoalAsync(Goal goal)
        {
            return await _database.DeleteAsync(goal);

        }

        public async Task<int> AddGoalTaskAsync(GoalTask goalTask)
        {
            return await _database.InsertAsync(goalTask);
        }

        public async Task<List<GoalTask>> GetTasksByGoalAsync(int goalId)
        {
            return await _database.Table<GoalTask>()
                .Where(t => t.GoalId == goalId)
                .ToListAsync();
        }

        public async Task<int> UpdateGoalTaskAsync(GoalTask goalTask)
        {
            return await _database.UpdateAsync(goalTask);
        }

        public async Task<int> DeleteGoalTaskAsync(GoalTask goalTask)
        {
            return await _database.DeleteAsync(goalTask);
        }

        public async Task InitializeAsync()
        {
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Goal>();
            await _database.CreateTableAsync<GoalTask>();
        }

        public async Task<int> RegisterUserAsync(User user)
        {
            return await _database.InsertAsync(user);
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = await _database.Table<User>()
                .Where(u => u.Username == username && u.Password == password)
                .FirstOrDefaultAsync();

            return user != null;
        }

        public async Task<bool> DoesUserExistAsync(string username)
        {
            var user = await _database.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();

            return user != null;
        }

        public async Task<User?> GetUserAsync(string username)
        {
            return await _database.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();
        }
    }



}
