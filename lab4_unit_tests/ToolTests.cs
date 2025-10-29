using lab4_wpf.lab4;
using lab4_wpf.lab5;
namespace lab4_unit_tests;

[TestClass]
public class ToolTests
{
    [TestMethod]
    public void Constructor_InvalidWeight_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Hammer("Wood", "Nailing", 0.0, 5));
        Assert.ThrowsException<ArgumentException>(() => new Drill(ChuckType.Keyless, "Drilling", -1.0, 5));
        Assert.ThrowsException<ArgumentException>(() => new Saw("Steel", "Cutting", 0.0, 3));
    }

    [TestMethod]
    public void Constructor_NegativeServiceLife_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Hammer("Wood", "Nailing", 1.0, -1));
        Assert.ThrowsException<ArgumentException>(() => new Drill(ChuckType.SDS, "Drilling", 1.2, -5));
        Assert.ThrowsException<ArgumentException>(() => new Saw("Steel", "Cutting", 2.0, -2));
    }
}
