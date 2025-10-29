using lab4_wpf.lab4;

namespace lab4_unit_tests;

[TestClass]
public class DrillTests
{
    [TestMethod]
    public void Drill_Use_DecrementsServiceLifeByTwo_WhenPositive()
    {
        var d = new Drill(ChuckType.Keyless, "Drilling", 2.0, 6);
        d.Use();
        Assert.AreEqual(5, d.ServiceLife);
    }

    [TestMethod]
    public void Drill_Use_AllowsNegativeResult_BasedOnImplementation()
    {
        var d = new Drill(ChuckType.Keyed, "Drilling", 2.0, 1);
        d.Use();
        Assert.AreEqual(0, d.ServiceLife);
    }

    [TestMethod]
    public void Drill_Sharpen_ReducesWeightAndSetsServiceLifeAtLeast10()
    {
        var d = new Drill(ChuckType.SDS, "Drilling", 1.5, 2);
        d.Sharpen();
        Assert.AreEqual(1.5 - 0.05, d.Weight);
        Assert.IsTrue(d.ServiceLife >= 10);
    }

    [TestMethod]
    public void Drill_Sharpen_Throws_WhenWeightTooSmall()
    {
        var d = new Drill(ChuckType.SDS, "Drilling", 1.0, 2);
        Assert.ThrowsException<InvalidOperationException>(() => d.Sharpen());
    }

    [TestMethod]
    public void Drill_PerformMaintenance_WhenRequiresService_UpdatesValues()
    {
        var d = new Drill(ChuckType.Keyless, "Drilling", 2.0, 0);
        d.PerformMaintenance();
        Assert.AreEqual(2.0 + 0.1, d.Weight);
        Assert.AreEqual(5, d.ServiceLife);
    }

    [TestMethod]
    public void Drill_PerformMaintenance_Throws_WhenNotNeeded()
    {
        var d = new Drill(ChuckType.Keyless, "Drilling", 2.0, 3);
        Assert.ThrowsException<InvalidOperationException>(() => d.PerformMaintenance());
    }

    [TestMethod]
    public void CalculateDrillingSpeed_ReturnsExpectedValues()
    {
        Assert.AreEqual(1000, new Drill(ChuckType.Keyed, "Drilling", 2.0, 5).CalcilateDrillingSpeed());
        Assert.AreEqual(1200, new Drill(ChuckType.Keyless, "Drilling", 2.0, 5).CalcilateDrillingSpeed());
        Assert.AreEqual(800, new Drill(ChuckType.SDS, "Drilling", 2.0, 5).CalcilateDrillingSpeed());
        Assert.AreEqual(1500, new Drill(ChuckType.Magnetic, "Drilling", 2.0, 5).CalcilateDrillingSpeed());
    }
}
