namespace TestStation.Core;

public enum SequencerState { Idle, Connecting, Running, Evaluating, Done, Aborted }

public class TestSequencer(IPumpDriver driver, IReadOnlyList<TestStep> steps, TimeSpan stepTimeout)
{
    public SequencerState State { get; private set; } = SequencerState.Idle;

    public async Task<TestRunResult> RunAsync(string serial, string stationId, CancellationToken ct = default)
    {
        var start = DateTime.UtcNow;
        var measurements = new List<StepMeasurement>();
        try
        {
            State = SequencerState.Connecting;
            await driver.ConnectAsync(serial, ct);

            State = SequencerState.Running;
            foreach (var step in steps)
            {
                using var stepCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                stepCts.CancelAfter(stepTimeout);                 // no step may hang forever
                var value = await step.Measure(driver, stepCts.Token);
                var result = step.Limit.IsWithin(value) ? StepResult.Pass : StepResult.Fail;
                measurements.Add(new(step.Name, value, step.Unit, step.Limit.Lower, step.Limit.Upper, result));
            }

            State = SequencerState.Evaluating;
            var overall = measurements.All(m => m.Result == StepResult.Pass) ? RunResult.Pass : RunResult.Fail;
            State = SequencerState.Done;
            return new(serial, stationId, start, DateTime.UtcNow, overall, measurements, null);
        }
        catch (Exception ex)  // includes timeout (OperationCanceledException)
        {
            State = SequencerState.Aborted;
            return new(serial, stationId, start, DateTime.UtcNow, RunResult.Error, measurements, ex.Message);
        }
        finally
        {
            await driver.SetSafeStateAsync();  // ALWAYS leave the device safe
        }
    }
}