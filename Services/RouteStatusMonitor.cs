using Microsoft.EntityFrameworkCore;
using UserMaintenance.Data;

namespace UserMaintenance.Services
{
    public class RouteStatusMonitor : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RouteStatusMonitor(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var context = scope.ServiceProvider
                        .GetRequiredService<ApplicationDbContext>();

                    var routes = await context.Routes.ToListAsync(stoppingToken);

                    var currentTime = DateTime.Now;

                    foreach (var route in routes)
                    {
                        var boardingDateTime = route.RouteDate.Date
                            .Add(route.BoardingTime.ToTimeSpan());

                        var departureDateTime = route.RouteDate.Date
                            .Add(route.DepartureTime.ToTimeSpan());

                        if (currentTime < boardingDateTime)
                        {
                            route.RouteStatus = "Available";
                        }
                        else if (currentTime < departureDateTime)
                        {
                            route.RouteStatus = "Boarding";
                        }
                        else
                        {
                            route.RouteStatus = "Departed";
                        }
                    }

                    await context.SaveChangesAsync(stoppingToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }
}