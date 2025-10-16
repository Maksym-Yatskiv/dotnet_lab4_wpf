using lab4_wpf.lab4;

namespace lab4_unit_tests;

[TestClass]
public class DrillTests
{
    [TestMethod]
    public void Drill_ClassName_IsDrill()
    {
        var d = new Drill(ChuckType.Keyed, "Drilling", 2.0, 6);
        Assert.AreEqual("Drill", d.ClassName);
    }

    [TestMethod]
    public void Drill_Use_DecrementsServiceLifeByTwo()
    {
        var d = new Drill(ChuckType.Keyless, "Drilling", 2.0, 6);
        d.Use();
        Assert.AreEqual(4, d.ServiceLife);
    }

    [TestMethod]
    public void Drill_Use_MayBecomeNegative_BasedOnImplementation()
    {
        var d = new Drill(ChuckType.Keyed, "Drilling", 2.0, 1);
        d.Use();
        Assert.AreEqual(-1, d.ServiceLife);
    }

    [TestMethod]
    public void Drill_Sharpen_SetsMinimumServiceLifeTo10()
    {
        var d = new Drill(ChuckType.SDS, "Drilling", 2.0, 3);
        d.Sharpen();
        Assert.AreEqual(10, d.ServiceLife);

        var d2 = new Drill(ChuckType.Magnetic, "Drilling", 2.0, 20);
        d2.Sharpen();
        Assert.AreEqual(20, d2.ServiceLife);
    }

    [TestMethod]
    public void CalculateDrillingSpeed_Keyed_Returns1000()
    {
        var d = new Drill(ChuckType.Keyed, "Drilling", 2.0, 5);
        Assert.AreEqual(1000, d.CalcilateDrillingSpeed());
    }

    [TestMethod]
    public void CalculateDrillingSpeed_Keyless_Returns1200()
    {
        var d = new Drill(ChuckType.Keyless, "Drilling", 2.0, 5);
        Assert.AreEqual(1200, d.CalcilateDrillingSpeed());
    }

    [TestMethod]
    public void CalculateDrillingSpeed_SDS_Returns800()
    {
        var d = new Drill(ChuckType.SDS, "Drilling", 2.0, 5);
        Assert.AreEqual(800, d.CalcilateDrillingSpeed());
    }

    [TestMethod]
    public void CalculateDrillingSpeed_Magnetic_Returns1500()
    {
        var d = new Drill(ChuckType.Magnetic, "Drilling", 2.0, 5);
        Assert.AreEqual(1500, d.CalcilateDrillingSpeed());
    }
}
