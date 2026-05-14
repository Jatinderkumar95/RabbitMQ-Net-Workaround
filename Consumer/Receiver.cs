using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Consumer
{
    internal class Receiver
    {
        static async Task Main(string[] args)
        {
            string queueName = "order-processing-queue";
            var factoryConnection = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };
            using (var connection = await factoryConnection.CreateConnectionAsync())
            {
                using (var channel = await connection.CreateChannelAsync())
                {
                    await channel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false, noWait: true, arguments: new Dictionary<string, object?>
            {
                { "x-message-ttl",10 }
            });
                    var consumer = new AsyncEventingBasicConsumer(channel);
                    consumer.ReceivedAsync += (model, message) =>
                    {
                        Console.WriteLine(Encoding.UTF8.GetString(message.Body.ToArray()));
                        return default;
                    };
                }
            }
        }
    }
}
