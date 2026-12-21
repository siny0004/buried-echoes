using NUnit.Framework;

public class DrillHeatControllerTests
{
    private DrillHeatController controller;

    [SetUp]
    public void SetUp()
    {
        controller = new DrillHeatController();
    }

    [Test]
    public void DrillStartsRunningOnFreshPress()
    {
        Assert.IsFalse(controller.CanDrill);

        controller.Tick(0.02f, true);

        Assert.IsTrue(controller.CanDrill);
    }

    [Test]
    public void DrillGeneratesHeatWhileRunning()
    {
        controller.Tick(0f, true);
        controller.Tick(2f, true);

        Assert.AreEqual(50f, controller.Heat, 0.001f);
        Assert.IsTrue(controller.CanDrill);
    }

    [Test]
    public void DrillCoolsDownWhenReleased()
    {
        controller.Tick(0f, true);
        controller.Tick(2f, true);

        Assert.AreEqual(50f, controller.Heat, 0.001f);

        controller.Tick(1f, false);

        Assert.IsFalse(controller.CanDrill);

        controller.Tick(1f, false);

        Assert.AreEqual(30f, controller.Heat, 0.001f);
    }

    [Test]
    public void DrillOverheatsAtMaximumHeat()
    {
        controller.Tick(0f, true);
        controller.Tick(4f, true);

        Assert.AreEqual(100f, controller.Heat, 0.001f);
        Assert.IsTrue(controller.IsOverheated);
        Assert.IsFalse(controller.CanDrill);
    }

    [Test]
    public void OverheatedDrillCannotRunWhileCooling()
    {
        controller.Tick(0f, true);
        controller.Tick(4f, true);

        controller.Tick(2f, true);

        Assert.AreEqual(60f, controller.Heat, 0.001f);
        Assert.IsTrue(controller.IsOverheated);
        Assert.IsFalse(controller.CanDrill);
    }

    [Test]
    public void DrillRecoversAtThirtyHeat()
    {
        controller.Tick(0f, true);
        controller.Tick(4f, true);

        controller.Tick(3.5f, true);

        Assert.AreEqual(30f, controller.Heat, 0.001f);
        Assert.IsFalse(controller.IsOverheated);
        Assert.IsFalse(controller.CanDrill);
    }

    [Test]
    public void HoldingMouseAfterRecoveryDoesNotRestartDrill()
    {
        controller.Tick(0f, true);
        controller.Tick(4f, true);
        controller.Tick(3.5f, true);

        controller.Tick(1f, true);

        Assert.IsFalse(controller.CanDrill);
    }

    [Test]
    public void DrillRequiresFreshPressAfterRecovery()
    {
        controller.Tick(0f, true);
        controller.Tick(4f, true);
        controller.Tick(3.5f, true);

        // Still holding: drill remains inactive.
        controller.Tick(0.1f, true);
        Assert.IsFalse(controller.CanDrill);

        // Release, then press again.
        controller.Tick(0.1f, false);
        controller.Tick(0.1f, true);

        Assert.IsTrue(controller.CanDrill);
    }

    [Test]
    public void HeatNeverExceedsMaximumOrDropsBelowZero()
    {
        controller.Tick(0f, true);
        controller.Tick(100f, true);

        Assert.AreEqual(100f, controller.Heat, 0.001f);

        controller.Tick(100f, false);
        controller.Tick(100f, false);

        Assert.AreEqual(0f, controller.Heat, 0.001f);
    }

    [Test]
    public void NegativeDeltaTimeIsIgnored()
    {
        controller.Tick(0f, true);
        controller.Tick(1f, true);

        float previousHeat = controller.Heat;

        controller.Tick(-1f, true);

        Assert.AreEqual(previousHeat, controller.Heat, 0.001f);
    }
}