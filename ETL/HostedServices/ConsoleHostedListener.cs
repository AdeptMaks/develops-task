using ETL.Domain.Interfaces.Services;
using ETL.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ETL.HostedServices;

public class ConsoleHostedListener(ILogger<ConsoleHostedListener> logger, IServiceProvider sp) : IHostedService
{
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private Task _listeningTask = Task.CompletedTask;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("ETL Hosted Service is starting.");

        _listeningTask = Task.Run(() => ListenToUrls(_cancellationTokenSource.Token), cancellationToken);

        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("ETL Hosted Service is stopping.");
        _cancellationTokenSource.Cancel();
        await _listeningTask;
    }

    private async Task ListenToUrls(CancellationToken cancellationToken)
    {
        Console.WriteLine("Listening to URLs...\nInput url(or 'exit' to stop):");
        while (!cancellationToken.IsCancellationRequested)
        {
            var input = Console.ReadLine();
            // maybe we need to end entire application?
            if (input != null && input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            using var scope = sp.CreateScope();
            var urlService = scope.ServiceProvider.GetRequiredService<IUrlService>();
            var response = await urlService.ExtractRecords(input!, cancellationToken);
            if (response.IsFailure)
            {
                Console.WriteLine(response.ErrorMessage);
                continue;
            }
            var (trips, duplicates) = await urlService.TransformRecords(response.Value!, cancellationToken);

            if (duplicates.Count > 0)
            {
                await urlService.HandleDuplicates(duplicates, cancellationToken);
            }
            await urlService.SaveRecords(trips, cancellationToken);
            Console.WriteLine("Data is successfully processed!");
            break;
        }
    }
}