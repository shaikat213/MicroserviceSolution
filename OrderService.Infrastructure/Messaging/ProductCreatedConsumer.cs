using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Events;

namespace OrderService.Infrastructure.Messaging
{
    public class ProductCreatedConsumer: BackgroundService
    {
        private readonly IConfiguration _config;

        public ProductCreatedConsumer(IConfiguration config)
        {
            _config = config;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _config["RabbitMQ:Host"],
                UserName = _config["RabbitMQ:Username"],
                Password = _config["RabbitMQ:Password"]
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.ExchangeDeclare(
                exchange: _config["RabbitMQ:Exchange"],
                type: ExchangeType.Fanout,
                durable: true
            );

            channel.QueueDeclare(
                queue: _config["RabbitMQ:Queue"],
                durable: true,
                exclusive: false,
                autoDelete: false
            );

            channel.QueueBind(
                queue: _config["RabbitMQ:Queue"],
                exchange: _config["RabbitMQ:Exchange"],
                routingKey: ""
            );

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += (sender, args) =>
            {
                var body = args.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var @event = JsonSerializer.Deserialize<ProductCreatedEvent>(json);

                Console.WriteLine($"📦 Product received: {@event!.Name}");
            };

            channel.BasicConsume(
                queue: _config["RabbitMQ:Queue"],
                autoAck: true,
                consumer: consumer
            );

            return Task.CompletedTask;
        }
    }
}
