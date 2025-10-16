using lab4_wpf.lab4;

namespace lab4_unit_tests;

[TestClass]
public class MaintenanceAnalyzeTests
{
    [TestMethod]
    public void TotalWeightNeedingService_SumsWeightsOfToolsWithRequiresServiceTrue()
    {
        var tools = new List<Tool>
            {
                new Hammer("Wood", "Nail", 1.0, 0),
                new Hammer("Wood", "Nail", 2.0, 1),
                new Drill(ChuckType.Keyless, "Drill", 3.5, 0),
                new Drill(ChuckType.SDS, "Drill", 4.0, 5)
            };

        double total = MaintenanceAnalyze.TotalWeightNeedingService(tools);
        Assert.AreEqual(1.0 + 3.5, total);
    }

    [TestMethod]
    public void TotalWeightNeedingService_EmptyList_ReturnsZero()
    {
        var empty = new List<Tool>();
        var total = MaintenanceAnalyze.TotalWeightNeedingService(empty);
        Assert.AreEqual(0.0, total);
    }
}
