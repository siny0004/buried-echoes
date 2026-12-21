public class DrillReadyState : IDrillHeatState
{
    private readonly DrillHeatController controller;

    public bool IsRunning => false;

    public DrillReadyState(DrillHeatController controller)
    {
        this.controller = controller;
    }

    public void Update(float deltaTime, bool runRequested)
    {
        // The drill cools down while idle.
        controller.CoolDown(deltaTime);

        // Only start drilling on a fresh mouse press.
        if (controller.PressedThisFrame)
        {
            controller.EnterRunning();
        }
    }
}