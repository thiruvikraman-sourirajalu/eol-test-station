namespace TestStation.Core;

public interface IPumpDriver
{
    Task ConnectAsync(string serialNumber, CancellationToken ct);
    Task<double> MeasureLeakRateAsync(CancellationToken ct);     // uL/min
    Task<double> MeasureMaxPressureAsync(CancellationToken ct);  // bar
    Task<double> MeasureFlowAccuracyAsync(CancellationToken ct); // % deviation
    Task SetSafeStateAsync();                                    // depressurize, stop pump
}