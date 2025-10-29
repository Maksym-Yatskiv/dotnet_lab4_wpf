using lab4_wpf.lab4;

namespace lab4_unit_tests;

[TestClass]
public class HammerTests
{
    [TestMethod]
    public void Hammer_Use_DecrementsServiceLifeByOne()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 3);
        h.Use();
        Assert.AreEqual(2, h.ServiceLife);
    }

    [TestMethod]
    public void Hammer_Use_DoesNotDecrease_WhenZero()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 0);
        h.Use();
        Assert.AreEqual(0, h.ServiceLife);
    }

    [TestMethod]
    public void Hammer_Sharpen_ReducesWeightAndSetsServiceLifeAtLeast10()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 2);
        h.Sharpen();
        Assert.AreEqual(1.5 - 0.05, h.Weight);
        Assert.IsTrue(h.ServiceLife >= 10);
    }

    [TestMethod]
    public void Hammer_Sharpen_Throws_WhenWeightTooSmall()
    {
        var h = new Hammer("Wood", "Nailing", 1.0, 2);
        Assert.ThrowsException<InvalidOperationException>(() => h.Sharpen());
    }

    [TestMethod]
    public void Hammer_PerformMaintenance_WhenRequiresService_UpdatesValues()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 0);
        h.PerformMaintenance();
        Assert.AreEqual(1.5 + 0.1, h.Weight, 1e-9);
        Assert.AreEqual(5, h.ServiceLife);
    }

    [TestMethod]
    public void Hammer_PerformMaintenance_Throws_WhenNotNeeded()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 3);
        Assert.ThrowsException<InvalidOperationException>(() => h.PerformMaintenance());
    }

    [TestMethod]
    public void Hammer_AdditionalInfo_Validation_ThrowsOnEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() => new Hammer("", "Nailing", 1.2, 5));
        Assert.ThrowsException<ArgumentException>(() => new Hammer("   ", "Nailing", 1.2, 5));
    }

    [TestMethod]
    public void Hammer_CheckForWear_ReturnsExpectedContent()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 1);
        var s = h.CheckForWear();
        Assert.IsTrue(s.Contains("Термін служби"));
        Assert.IsTrue(s.Contains("Чи потребує обслуговування"));
    }
}
