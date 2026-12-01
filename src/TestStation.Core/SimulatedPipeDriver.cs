namespace TestStation.Core;

public class SimulatedPumpDriver : IPumpDriver
{
    private readonly Random _rng = new();
    private double _drift;  // simulates a slowly degrading supplier part

    public Task ConnectAsync(string serial, CancellationToken ct) => Task.Delay(200, ct);

    public async Task<double> MeasureLeakRateAsync(CancellationToken ct)
    { await Task.Delay(300, ct); return Math.Abs(Normal(0.8, 0.4)); }

    public async Task<double> MeasureMaxPressureAsync(CancellationToken ct)
    { await Task.Delay(300, ct); _drift += 0.05; return Normal(1300 - _drift, 15); }

    public async Task<double> MeasureFlowAccuracyAsync(CancellationToken ct)
    { await Task.Delay(300, ct); return Normal(0, 0.35); }

    public Task SetSafeStateAsync() => Task.CompletedTask;

    private double Normal(double mean, double sd)  // Box-Muller
    {
        double u1 = 1.0 - _rng.NextDouble(), u2 = _rng.NextDouble();
        return mean + sd * Math.Sqrt(-2 * Math.Log(u1)) * Math.Sin(2 * Math.PI * u2);
    }
}