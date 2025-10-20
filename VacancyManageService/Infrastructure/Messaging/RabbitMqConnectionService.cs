using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;

namespace VacancyManageService.Infrastructure.Messaging;

public class RabbitMqConnectionService : IHostedService, IDisposable
{
    private readonly ConnectionFactory _factory;
    private IConnection _connection;
    public IChannel? Channel { get; set; }

    public RabbitMqConnectionService(string hostname, string username, string password)
    {
        _factory = new ConnectionFactory()
        {
            HostName = hostname,
            UserName = username,
            Password = password,
            AutomaticRecoveryEnabled = true,
        };
    }
    
    public void Dispose()
    {
        Channel?.Dispose();
        _connection.Dispose();
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _connection = await _factory.CreateConnectionAsync(cancellationToken);
        Channel = await _connection.CreateChannelAsync();

        await Channel.ExchangeDeclareAsync("vacancy_exchange", ExchangeType.Topic, durable: true);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Channel?.CloseAsync();
        _connection.CloseAsync();
        return Task.CompletedTask;
    }
}