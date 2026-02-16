using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LinearPMBackend.Hubs
{
    [Authorize]
    public class RealtimeHub : Hub
    {
        public const string TaskGroupPrefix = "task-";
        public const string ProjectGroupPrefix = "project-";

        public Task JoinTaskChannel(int taskId) =>
            Groups.AddToGroupAsync(Context.ConnectionId, $"{TaskGroupPrefix}{taskId}");

        public Task LeaveTaskChannel(int taskId) =>
            Groups.RemoveFromGroupAsync(Context.ConnectionId, $"{TaskGroupPrefix}{taskId}");

        public Task JoinProjectChannel(int projectId) =>
            Groups.AddToGroupAsync(Context.ConnectionId, $"{ProjectGroupPrefix}{projectId}");

        public Task LeaveProjectChannel(int projectId) =>
            Groups.RemoveFromGroupAsync(Context.ConnectionId, $"{ProjectGroupPrefix}{projectId}");
    }
}









