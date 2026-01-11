using Castle.Core.Logging;
using CQRS.Core.Consumers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Post.Query.Infrastructure.Consumers
{
    public class ConsumerHostedService(ILogger<ConsumerHostedService> logger, IServiceProvider serviceProvider) : IHostedService
    {
        private readonly ILogger<ConsumerHostedService> _logger = logger;
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Consumer Hosted Service");

            using IServiceScope scope = _serviceProvider.CreateScope();

            var eventConsumer = scope.ServiceProvider.GetRequiredService<IEventConsumer>();
            var topic = Environment.GetEnvironmentVariable("KAFKA_TOPIC");
            
            if (string.IsNullOrWhiteSpace(topic))
            {
                _logger.LogError("KAFKA_TOPIC environment variable is not set. Consumer will not start.");
                throw new InvalidOperationException("KAFKA_TOPIC environment variable is required.");
            }

            _logger.LogInformation("Starting consumer for topic: {Topic}", topic);
            Task.Run(() => eventConsumer.Consume(topic), cancellationToken);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping Consumer Hosted Service");

            return Task.CompletedTask;
        }
    }
}
