public class DrillHeatController
{
    // Heat configuration.
    public const float MaxHeat = 100f;
    public const float HeatPerSecond = 25f;
    public const float CoolingPerSecond = 20f;
    public const float RecoveryHeat = 30f;

    // Current heat level.
    public float Heat { get; private set; }

    // State instances.
    private readonly IDrillHeatState readyState;
    private readonly IDrillHeatState runningState;
    private readonly IDrillHeatState overheatedState;

    private IDrillHeatState currentState;

    // Track input to detect a new mouse press.
    private bool wasRunRequested;

    internal bool PressedThisFrame { get; private set; }

    // Public information for the digging system and UI.
    public bool CanDrill => currentState.IsRunning;
    public bool IsOverheated => currentState == overheatedState;
    public float HeatPercent => Heat / MaxHeat;

    public DrillHeatController()
    {
        readyState = new DrillReadyState(this);
        runningState = new DrillRunningState(this);
        overheatedState = new DrillOverheatedState(this);

        currentState = readyState;
        Heat = 0f;
    }

    public void Tick(float deltaTime, bool runRequested)
    {
        // Ignore invalid or negative time values.
        if (float.IsNaN(deltaTime) ||
            float.IsInfinity(deltaTime) ||
            deltaTime < 0f)
        {
            return;
        }

        // A new press occurs only when the button
        // changes from released to held.
        PressedThisFrame =
            runRequested && !wasRunRequested;

        currentState.Update(deltaTime, runRequested);

        wasRunRequested = runRequested;
    }

    internal void AddHeat(float deltaTime)
    {
        Heat += HeatPerSecond * deltaTime;

        if (Heat > MaxHeat)
            Heat = MaxHeat;
    }

    internal void CoolDown(float deltaTime)
    {
        Heat -= CoolingPerSecond * deltaTime;

        if (Heat < 0f)
            Heat = 0f;
    }

    internal void EnterReady()
    {
        currentState = readyState;
    }

    internal void EnterRunning()
    {
        currentState = runningState;
    }

    internal void EnterOverheated()
    {
        currentState = overheatedState;
    }
}