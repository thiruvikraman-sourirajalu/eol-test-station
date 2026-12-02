using TestStation.Core;

namespace TestStation.Tests;

// A fake driver: returns exactly the values we set, so tests are predictable
class FakePumpDriver : IPumpDriver
{
    public double Leak = 0.5, Pressure = 1300, Flow = 0.1;
    public bool HangOnPressure, SafeStateCalled;

    public Task ConnectAsync(string s, CancellationToken ct) => Task.CompletedTask;
    public Task<double> MeasureLeakRateAsync(CancellationToken ct) => Task.FromResult(Leak);
    public async Task<double> MeasureMaxPressureAsync(CancellationToken ct)
    {
        if (HangOnPressure) await Task.Delay(Timeout.Infinite, ct); // simulates a frozen device
        return Pressure;
    }
    public Task<double> MeasureFlowAccuracyAsync(CancellationToken ct) => Task.FromResult(Flow);
    public Task SetSafeStateAsync() { SafeStateCalled = true; return Task.CompletedTask; }
}

public class SequencerTests
{
    private static TestSequencer Create(FakePumpDriver d) =>
        new(d, PumpTestPlan.Default(), TimeSpan.FromMilliseconds(200));

    [Fact]
    public async Task AllValuesWithinLimits_ReturnsPass()
    {
        var r = await Create(new FakePumpDriver()).RunAsync("SN1", "T");
        Assert.Equal(RunResult.Pass, r.Result);
        Assert.Equal(3, r.Measurements.Count);
    }

    [Fact]
    public async Task PressureTooLow_ReturnsFail_ButMeasuresAllSteps()
    {
        var r = await Create(new FakePumpDriver { Pressure = 1100 }).RunAsync("SN2", "T");
        Assert.Equal(RunResult.Fail, r.Result);
        Assert.Equal(3, r.Measurements.Count);
    }

    [Fact]
    public async Task HangingDevice_TimesOut_ReturnsError_AndSetsSafeState()
    {
        var d = new FakePumpDriver { HangOnPressure = true };
        var r = await Create(d).RunAsync("SN3", "T");
        Assert.Equal(RunResult.Error, r.Result);
        Assert.True(d.SafeStateCalled);
    }

    [Theory]
    [InlineData(1250, RunResult.Pass)]   // exactly on lower limit
    [InlineData(1350, RunResult.Pass)]   // exactly on upper limit
    [InlineData(1249.9, RunResult.Fail)] // just below
    [InlineData(1350.1, RunResult.Fail)] // just above
    public async Task PressureBoundaries(double pressure, RunResult expected)
    {
        var r = await Create(new FakePumpDriver { Pressure = pressure }).RunAsync("SN4", "T");
        Assert.Equal(expected, r.Result);
    }
}