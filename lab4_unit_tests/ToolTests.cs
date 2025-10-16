using lab4_wpf.lab4;
namespace lab4_unit_tests;

[TestClass]
public class ToolTests
{
    [TestMethod]
    public void Hammer_Constructor_InvalidWeight_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Hammer("Wood", "Nailing", 0.0, 5));
        Assert.ThrowsException<ArgumentException>(() => new Hammer("Wood", "Nailing", -1.0, 5));
    }

    [TestMethod]
    public void Drill_Constructor_InvalidWeight_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Drill(ChuckType.Keyless, "Drilling", 0.0, 5));
        Assert.ThrowsException<ArgumentException>(() => new Drill(ChuckType.Keyless, "Drilling", -2.0, 5));
    }

    [TestMethod]
    public void Tool_Constructor_NegativeServiceLife_Throws()
    {
        Assert.ThrowsException<ArgumentException>(() => new Hammer("Wood", "Nailing", 1.2, -1));
        Assert.ThrowsException<ArgumentException>(() => new Drill(ChuckType.SDS, "Drilling", 1.2, -5));
    }
}
