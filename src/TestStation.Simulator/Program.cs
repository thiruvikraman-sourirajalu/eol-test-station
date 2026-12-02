using System.Text.Json;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using TestStation.Core;

// Block 1: settings – where is the broker, which station am I?
var host = Environment.GetEnvironmentVariable("MQTT_HOST") ?? "localhost";
var stationId = Environment.GetEnvironmentVariable("STATION_ID") ?? "EOL-01";

// Block 2: connect to the broker, retry until it answers
using var mqtt = new MqttFactory().CreateMqttClient();
var options = new MqttClientOptionsBuilder().WithTcpServer(host, 1883).WithClientId(stationId).Build();

while (!mqtt.IsConnected)
{
    try { await mqtt.ConnectAsync(options); }
    catch { Console.WriteLine("Broker not reachable, retry in 2 s"); await Task.Delay(2000); }
}
Console.WriteLine($"Connected to broker as {stationId}");

// Block 3: build the test sequencer (your code from step 2)
var sequencer = new TestSequencer(new SimulatedPumpDriver(), PumpTestPlan.Default(), TimeSpan.FromSeconds(5));
var counter = 1;

// Block 4: production loop – test a pump, publish the result, next pump
while (true)
{
    var serial = $"PUMP{counter++:D6}";
    var result = await sequencer.RunAsync(serial, stationId);

    var json = JsonSerializer.Serialize(result, JsonDefaults.Options);
    await mqtt.PublishAsync(new MqttApplicationMessageBuilder()
        .WithTopic($"teststation/{stationId}/results")
        .WithPayload(json)
        .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
        .Build());

    Console.WriteLine($"{serial}: {result.Result}");
    await Task.Delay(3000);
}