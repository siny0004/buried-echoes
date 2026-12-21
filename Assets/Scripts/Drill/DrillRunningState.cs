public class DrillRunningState : IDrillHeatState
{
    private readonly DrillHeatController controller;

    public bool IsRunning => true;

    public DrillRunningState(DrillHeatController controller)
    {
        this.controller = controller;
    }

    public void Update(float deltaTime, bool runRequested)
    {
        // Stop drilling when the mouse button is released.
        if (!runRequested)
        {
            controller.EnterReady();
            return;
        }

        // Generate heat while the drill is running.
        controller.AddHeat(deltaTime);

        // Overheat when the maximum temperature is reached.
        if (controller.Heat >= DrillHeatController.MaxHeat)
        {
            controller.EnterOverheated();
        }
    }
}