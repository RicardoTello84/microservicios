using System.Text;
using RabbitMQ.Client;
using ClientesService.Interfaces;

namespace ClientesService.Infrastructure.Messaging;
public class RabbitMqMessageBus : IMessageBus, IDisposable
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _user;
    private readonly string _pass;

    private IConnection? _conn;
    private IModel? _ch;
    private readonly object _sync = new();

    public RabbitMqMessageBus(string hostName = "localhost", int port = 5672, string user = "guest", string pass = "guest")
    {
        _host = hostName; _port = port; _user = user; _pass = pass;
    }

    private void EnsureConnectedWithRetry()
    {
        if (_conn is { IsOpen: true } && _ch is { IsOpen: true }) return;

        lock (_sync)
        {
            if (_conn is { IsOpen: true } && _ch is { IsOpen: true }) return;

            var factory = new ConnectionFactory
            {
                HostName = _host,
                Port = _port,
                UserName = _user,
                Password = _pass,
                AutomaticRecoveryEnabled = true,
                TopologyRecoveryEnabled = true,
                RequestedConnectionTimeout = TimeSpan.FromSeconds(5)
            };

            var tries = 0;
            var maxTries = 10;
            var delay = TimeSpan.FromSeconds(2);

            while (tries < maxTries)
            {
                try
                {
                    _conn?.Dispose();
                    _ch?.Dispose();
                    _conn = factory.CreateConnection();
                    _ch = _conn.CreateModel();
                    return; // conectado
                }
                catch
                {
                    tries++;
                    Thread.Sleep(delay);
                    // backoff simple (máximo 15s)
                    var nextSeconds = Math.Min(15, delay.TotalSeconds + 2);
                    delay = TimeSpan.FromSeconds(nextSeconds);
                }
            }

            throw new InvalidOperationException("No fue posible conectar con RabbitMQ tras varios reintentos.");
        }
    }

    public Task PublishAsync(string topic, string message, CancellationToken ct = default)
    {
        EnsureConnectedWithRetry();

        _ch!.ExchangeDeclare(exchange: topic, type: ExchangeType.Fanout, durable: true, autoDelete: false);
        var body = Encoding.UTF8.GetBytes(message);
        _ch.BasicPublish(exchange: topic, routingKey: "", basicProperties: null, body: body);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        try { _ch?.Close(); } catch { }
        try { _conn?.Close(); } catch { }
        _ch?.Dispose();
        _conn?.Dispose();
    }
}
