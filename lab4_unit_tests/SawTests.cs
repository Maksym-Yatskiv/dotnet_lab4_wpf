using lab4_wpf.lab5;

namespace lab4_unit_tests;

[TestClass]
public class SawTests
{
    [TestMethod]
    public void Saw_Use_DecrementsServiceLifeByOne()
    {
        var s = new Saw("Steel", "Cutting", 2.0, 5);
        s.Use();
        Assert.AreEqual(4, s.ServiceLife);
    }

    [TestMethod]
    public void Saw_Sharpen_ReducesWeightAndSetsServiceLifeAtLeast10()
    {
        var s = new Saw("Steel", "Cutting", 1.5, 2);
        s.Sharpen();
        Assert.AreEqual(1.5 - 0.05, s.Weight, 1e-9);
        Assert.IsTrue(s.ServiceLife >= 10);
    }

    [TestMethod]
    public void Saw_Sharpen_Throws_WhenWeightTooSmall()
    {
        var s = new Saw("Steel", "Cutting", 1.0, 2);
        Assert.ThrowsException<InvalidOperationException>(() => s.Sharpen());
    }

    [TestMethod]
    public void Saw_PerformMaintenance_WhenRequiresService_UpdatesValues()
    {
        var s = new Saw("Steel", "Cutting", 2.0, 0);
        s.PerformMaintenance();
        Assert.AreEqual(2.0 + 0.1, s.Weight, 1e-9);
        Assert.AreEqual(5, s.ServiceLife);
    }

    [TestMethod]
    public void Saw_PerformMaintenance_Throws_WhenNotNeeded()
    {
        var s = new Saw("Steel", "Cutting", 2.0, 3);
        Assert.ThrowsException<InvalidOperationException>(() => s.PerformMaintenance());
    }

    [TestMethod]
    public void Saw_AdditionalInfo_Validation_ThrowsOnEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Saw("", "Cutting", 1.2, 5));
        Assert.ThrowsException<ArgumentException>(() => new Saw("   ", "Cutting", 1.2, 5));
    }
}
