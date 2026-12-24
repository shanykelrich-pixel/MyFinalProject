
using MyWay.Models;

namespace MyWay.Services
{
    public interface IDatabaseService
    {
        // אתחול מסד הנתונים
        Task InitializeAsync();

        // פעולות משתמשים
        Task<int> RegisterUserAsync(User user);
        Task<bool> ValidateUserAsync(string username, string password);
        Task<bool> DoesUserExistAsync(string username);
        Task<User?> GetUserAsync(string username);

        // פעולות מטרות
        Task<int> AddGoalAsync(Goal goal);
        Task<List<Goal>> GetGoalsByUserAsync(int userId);
        Task<int> UpdateGoalAsync(Goal goal);
        Task<int> DeleteGoalAsync(Goal goal);

        // פעולות משימות
        Task<int> AddGoalTaskAsync(GoalTask goalTask);
        Task<List<GoalTask>> GetTasksByGoalAsync(int goalId);
        Task<int> UpdateGoalTaskAsync(GoalTask goalTask);
        Task<int> DeleteGoalTaskAsync(GoalTask goalTask);
    }
}
