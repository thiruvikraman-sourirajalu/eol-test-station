namespace TestStation.Core;

public record TestStep(string Name, string Unit, Limit Limit,
                       Func<IPumpDriver, CancellationToken, Task<double>> Measure);

public static class PumpTestPlan
{
    public static IReadOnlyList<TestStep> Default() =>
    [
        new("LeakTest",     "uL/min", new Limit(0, 2.0),     (d, ct) => d.MeasureLeakRateAsync(ct)),
        new("PressureTest", "bar",    new Limit(1250, 1350), (d, ct) => d.MeasureMaxPressureAsync(ct)),
        new("FlowAccuracy", "%",      new Limit(-1.0, 1.0),  (d, ct) => d.MeasureFlowAccuracyAsync(ct)),
    ];
}