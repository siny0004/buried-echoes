public interface IDrillHeatState
{
    // Whether the drill motor is currently allowed to run.
    bool IsRunning { get; }

    // Update the behavior of the current state.
    void Update(float deltaTime, bool runRequested);
}