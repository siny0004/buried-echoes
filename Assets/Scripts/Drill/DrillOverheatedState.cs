public class DrillOverheatedState : IDrillHeatState
{
    private readonly DrillHeatController controller;

    // The drill cannot operate while overheated.
    public bool IsRunning => false;

    public DrillOverheatedState(DrillHeatController controller)
    {
        this.controller = controller;
    }

    public void Update(float deltaTime, bool runRequested)
    {
        // Cool down regardless of whether the
        // player is holding the mouse button.
        controller.CoolDown(deltaTime);

        // Recover once the heat reaches 30.
        if (controller.Heat <= DrillHeatController.RecoveryHeat)
        {
            controller.EnterReady();
        }
    }
}