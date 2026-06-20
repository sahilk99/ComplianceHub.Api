using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Compliance_Hub.api.Hubs
{
    public class NameUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            // First look for custom "userId" claim, fallback to standard NameIdentifier
            return connection.User?.FindFirst("userId")?.Value 
                   ?? connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
