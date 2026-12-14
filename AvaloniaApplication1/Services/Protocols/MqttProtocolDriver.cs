using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using AvaloniaApplication1.Models;
using AvaloniaApplication1.Models.Config;
using MQTTnet;
using MQTTnet.Client;

namespace AvaloniaApplication1.Services.Protocols
{
    public class MqttProtocolDriver : IProtocolDriver
    {
        public string ConnectionId { get; }
        public bool IsConnected => _mqttClient?.IsConnected == true;
        private readonly ConnectionConfig _config;
        private readonly IApplicationLogger? _logger;
        private readonly IEnumerable<string> _topicsToSubscribe;
        private readonly Subject<TagData> _rawTagUpdates = new();
        private readonly ISubject<TagData> _tagUpdates;
        private IMqttClient? _mqttClient;

        public IObservable<TagData> TagUpdates => _tagUpdates;

        public MqttProtocolDriver(ConnectionConfig config, IEnumerable<string> topicsToSubscribe, IApplicationLogger? logger = null)
        {
            _config = config;
            _logger = logger;
            ConnectionId = config.Id;
            _topicsToSubscribe = topicsToSubscribe.Distinct().ToList();
            _tagUpdates = Subject.Synchronize(_rawTagUpdates);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(_config.Host, _config.Port)
                .WithCleanSession()
                .Build();

            _mqttClient.ApplicationMessageReceivedAsync += e =>
            {
                string topic = e.ApplicationMessage.Topic;
                string payload = System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);

                // Note: We used to parse data types here based on widget config. 
                // For a generic driver, we can parse as double/bool or just emit as string 
                // and let the view model handle it. For now, doing a basic heuristic or returning float/bool.
                
                object parsedVal = payload;
                if (payload == "1" || payload.Equals("true", StringComparison.OrdinalIgnoreCase))
                    parsedVal = true;
                else if (payload == "0" || payload.Equals("false", StringComparison.OrdinalIgnoreCase))
                    parsedVal = false;
                else if (float.TryParse(payload, NumberStyles.Float, CultureInfo.InvariantCulture, out float fVal)) 
                    parsedVal = fVal;

                _tagUpdates.OnNext(new TagData(ConnectionId, topic, parsedVal));
                return Task.CompletedTask;
            };

            _mqttClient.DisconnectedAsync += e =>
            {
                _logger?.Warning("MQTT", $"Disconnected from {_config.Host}:{_config.Port}: {e.Reason}");
                EmitCommFailure();
                return Task.CompletedTask;
            };

            // Reconnection loop
            Task.Run(async () =>
            {
                try
                {
                    while (!cancellationToken.IsCancellationRequested)
                    {
                        try
                        {
                            if (!_mqttClient.IsConnected)
                            {
                                _logger?.Information("MQTT", $"Connecting to {_config.Host}:{_config.Port}.");
                                await _mqttClient.ConnectAsync(options, cancellationToken);
                                _logger?.Information("MQTT", $"Connected to {_config.Host}:{_config.Port}.");

                                foreach (var topic in _topicsToSubscribe)
                                {
                                    await _mqttClient.SubscribeAsync(topic);
                                    _logger?.Information("MQTT", $"Subscribed to: {topic}");
                                }
                            }
                        }
                        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }
                        catch (Exception ex)
                        {
                            _logger?.Warning("MQTT", $"Connection failed: {ex.Message}", ex);
                            EmitCommFailure();
                        }

                        await Task.Delay(5000, cancellationToken);
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    // Normal shutdown.
                }
            }, cancellationToken).FireAndForget(_logger, context: "MqttProtocolDriver");

            return Task.CompletedTask;
        }

        private void EmitCommFailure()
        {
            var now = DateTime.UtcNow;
            foreach (var topic in _topicsToSubscribe)
            {
                _tagUpdates.OnNext(new TagData(ConnectionId, topic, null!, TagQuality.CommFailure, now));
            }
        }

        public async Task WriteAsync(string address, object value, CancellationToken cancellationToken)
        {
            if (_mqttClient == null || !_mqttClient.IsConnected)
            {
                throw new InvalidOperationException($"MQTT client for '{ConnectionId}' is not connected.");
            }

            string payload = value switch
            {
                bool b => b ? "true" : "false",
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value?.ToString() ?? ""
            };

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(address)
                .WithPayload(payload)
                .WithRetainFlag(false)
                .Build();

            await _mqttClient.PublishAsync(message, cancellationToken);
        }

        public async Task StopAsync()
        {
            if (_mqttClient != null)
            {
                await _mqttClient.DisconnectAsync();
                _mqttClient.Dispose();
                _mqttClient = null;
            }
        }

        public void Dispose()
        {
            _rawTagUpdates.Dispose();
            _mqttClient?.Dispose();
        }
    }
}
