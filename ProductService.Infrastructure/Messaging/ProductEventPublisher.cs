using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ProductService.Application.Interfaces;
using RabbitMQ.Client;
using Shared.Events;

namespace ProductService.Infrastructure.Messaging
{
    public class ProductEventPublisher:IProductEventPublisher
    {
        private readonly IConfiguration _config;

        public ProductEventPublisher(IConfiguration config)
        {
            _config = config;
        }

        public void Publish(int productId, string name, decimal price)
        {
            var factory = new ConnectionFactory
            {
                HostName = _config["RabbitMQ:Host"],
                UserName = _config["RabbitMQ:Username"],
                Password = _config["RabbitMQ:Password"]
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.ExchangeDeclare(
                exchange: _config["RabbitMQ:Exchange"],
                type: ExchangeType.Fanout,
                durable: true
            );

            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(new ProductCreatedEvent
                {
                    ProductId = productId,
                    Name = name,
                    Price = price
                })
            );

            channel.BasicPublish(
                exchange: _config["RabbitMQ:Exchange"],
                routingKey: "",
                body: body
            );
        }
    }
}
