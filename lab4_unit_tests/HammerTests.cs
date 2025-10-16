using lab4_wpf.lab4;

namespace lab4_unit_tests;

[TestClass]
public class HammerTests
{
    [TestMethod]
    public void Hammer_ClassName_IsHammer()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 3);
        Assert.AreEqual("Hammer", h.ClassName);
    }

    [TestMethod]
    public void Hammer_Use_DecrementsServiceLifeByOne()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 3);
        h.Use();
        Assert.AreEqual(2, h.ServiceLife);
    }

    [TestMethod]
    public void Hammer_Use_DoesNotMakeServiceLifeNegative()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 1);
        h.Use();
        Assert.AreEqual(0, h.ServiceLife);
        h.Use();
        Assert.AreEqual(0, h.ServiceLife);
    }

    [TestMethod]
    public void Hammer_Sharpen_SetsMinimumServiceLifeTo12()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 2);
        h.Sharpen();
        Assert.AreEqual(12, h.ServiceLife);

        var h2 = new Hammer("Wood", "Nailing", 1.5, 15);
        h2.Sharpen();
        Assert.AreEqual(15, h2.ServiceLife);
    }

    [TestMethod]
    public void Hammer_AdditionalInfo_Empty_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Hammer("", "Nailing", 1.2, 5));
        Assert.ThrowsException<ArgumentException>(() => new Hammer("   ", "Nailing", 1.2, 5));
    }

    [TestMethod]
    public void Hammer_CheckForWear_ContainsServiceLifeAndRequiresService()
    {
        var h = new Hammer("Wood", "Nailing", 1.5, 1);
        var s = h.CheckForWear();
        Assert.IsTrue(s.Contains("Термін служби"));
        Assert.IsTrue(s.Contains("Чи потребує обслуговування"));
    }
}
