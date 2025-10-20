using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;
using VacancyManageService.Application.Interfaces;

namespace VacancyManageService.Infrastructure.Messaging;

public class RabbitMqProducer : IMessageProducer
{
    private readonly IChannel _channel;

    public RabbitMqProducer(RabbitMqConnectionService rabbitMqConnectionService)
    {
        if (rabbitMqConnectionService.Channel == null)
        {
            throw new InvalidOperationException("RabbitMQ Channel is not initialized");
        }
        _channel = rabbitMqConnectionService.Channel;
    }
    public async Task PublishAsync<T>(string exchangeName, string routingKey, T message)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
        
        await _channel.BasicPublishAsync(exchange: exchangeName, routingKey: routingKey, body: body);
    }
}