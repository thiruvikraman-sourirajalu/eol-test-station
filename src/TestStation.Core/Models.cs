using System.Text.Json;
using System.Text.Json.Serialization;

namespace TestStation.Core;

public enum StepResult {Pass, Fail}
public enum RunResult {Pass, Fail, Error}

public record Limit(double Lower, double Upper) 
{
    public bool IsWithin(double value) => value >= Lower && value <= Upper;
}

public record StepMeasurement(string StepName, double Value, string Unit, double Lower, double Upper, StepResult Result);

public record TestRunResult(string SerialNumber, string StationId, 
DateTime StartUtc, DateTime EndUtc, 
RunResult Result, List<StepMeasurement> Measurements, string? ErrorMessage);

public static class JsonDefaults 
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) 
    {
        Converters = { new JsonStringEnumConverter() }
    };
}