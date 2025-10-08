using MonApiCore.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;


namespace MonApiCore.SinglR
{
    public class TetraHub : Hub
    {
        // public override async Task OnConnectedAsync()
        // {
        //     var role = Context.User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        //     await Groups.AddToGroupAsync(Context.ConnectionId, role);
        //     await base.OnConnectedAsync();
        // }

        // public async Task SendMessage(Message message)
        // {
        //     var role = Context.User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        //     if (message.Priority == Priority.Urgent)
        //     {
        //         await Clients.All.SendAsync("ReceiveUrgentMessage", message);
        //     }
        //     else
        //     {
        //         await Clients.Group(role).SendAsync("ReceiveMessage", message);
        //     }
        // }

        // [Authorize(Roles = "Admin,Supervisor")]
        // public async Task BroadcastSystemAlert(string alert)
        // {
        //     await Clients.Groups("Admin", "Supervisor").SendAsync("ReceiveSystemAlert", alert);
        // }

        // public async Task EmergencyCall(string fromUserId)
        // {
        //     await Clients.All.SendAsync("ReceiveEmergencyCall", fromUserId);
        // }

        // [Authorize(Roles = "Admin,Supervisor")]
        // public async Task GetHistory()
        // {
        //     await Clients.Caller.SendAsync("ReceiveHistory", new List<Message>());
        // }
        // Ajout d’un groupe dynamique par unité
        // public async Task JoinUnitGroup(string unitName)
        // {
        //     await Groups.AddToGroupAsync(Context.ConnectionId, unitName);
        // }

        // public async Task SendMessageToUnit(string unitName, Message message)
        // {
        //     await Clients.Group(unitName).SendAsync("ReceiveMessage", message);
        // }

        // // Signalement d’un incident
        public async Task ReportIncident(Incident incident)
        {
            await Clients.All.SendAsync("IncidentReported", incident);
        }

        // // Accusé de réception
        // public async Task AckMessage(int messageId)
        // {
        //     await Clients.Caller.SendAsync("MessageAcknowledged", messageId);
        // }

    }
}