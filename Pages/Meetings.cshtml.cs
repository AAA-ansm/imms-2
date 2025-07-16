using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class MeetingsModel : PageModel
{
    public List<Event> Meetings { get; set; } = new();

    public async Task OnGetAsync()
    {
        var clientId = "YOUR_CLIENT_ID";
        var tenantId = "YOUR_TENANT_ID";
        var clientSecret = "YOUR_CLIENT_SECRET";

        var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
        var graphClient = new GraphServiceClient(credential);

        // 获取本周的起止时间
        var today = DateTime.Today;
        var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
        var weekStart = today.AddDays(-1 * diff);
        var weekEnd = weekStart.AddDays(7);

        // 获取事件
        var events = await graphClient.Me.Events.GetAsync(requestConfig =>
        {
            requestConfig.QueryParameters.Filter =
                $"start/dateTime ge '{weekStart:yyyy-MM-ddTHH:mm:ss}' and end/dateTime le '{weekEnd:yyyy-MM-ddTHH:mm:ss}'";
            requestConfig.QueryParameters.Orderby = new[] { "start/dateTime" };
        });

        Meetings = events?.Value?.ToList() ?? new List<Event>();
    }
}