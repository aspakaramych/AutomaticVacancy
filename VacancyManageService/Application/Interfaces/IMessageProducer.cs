namespace VacancyManageService.Application.Interfaces;

public interface IMessageProducer
{
    Task PublishAsync<T>(string exchangeName, string routingKey, T message);
}