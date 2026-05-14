using RabbitMQ.Client;
using System.Text;
using System.Threading.Channels;

namespace Producer
{
    internal class Sender
    {
        static async Task Main(string[] args)
        {
            string queueName = "order-processing-queue";
            // AMQP (Advanced Message Queuing Protocol)
            // the ConnectionFactory is exactly what it sounds like: a "factory" that builds the connection between your code and the RabbitMQ broker
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest"
            };
            //This uses the factory settings to create the actual socket connection
            using var connection = await factory.CreateConnectionAsync();
            // Now you can create a channel and start messaging!
            using var channel = await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false,noWait:true,arguments:new Dictionary<string, object?>
            {
                { "x-message-ttl",10 }
            });
            string message = $"Order processed for id: {Guid.NewGuid()}";
            var body = Encoding.UTF8.GetBytes(message);
            await channel.BasicPublishAsync("", queueName, body);
            Console.ReadLine();
        }
       
    }
}
