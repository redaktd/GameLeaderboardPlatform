using Microsoft.AspNetCore.SignalR;

namespace GameLeaderboard.API.Hubs
{
    public class LeaderboardHub : Hub
    {
        public async Task JoinLevelGroup(int levelId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"level-{levelId}");
        }

        public async Task LeaveLevelGroup(int levelId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"level-{levelId}");
        }
    }
}
