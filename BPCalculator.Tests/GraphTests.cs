using Xunit;
using BPCalculator;

namespace BPCalculator.Tests;

public class GraphTests
{
    [Theory]
    [InlineData(70,20)]
    [InlineData(100,40)]
    [InlineData(115,50)]
    [InlineData(160,80)]
    [InlineData(190,100)]
    public void GraphCreationTestSystolic(int systolic, double predictedPosition)
    {
        var graph = new BloodPressure();
        {
            graph.Systolic = systolic;
        }
        var result = graph.SystolicChart;
        Assert.Equal(predictedPosition,result,2);
    }

    [Theory]
    [InlineData(40, 0)]
    [InlineData(55, 10)]
    [InlineData(70, 20)]
    [InlineData(85, 30)]
    [InlineData(100, 40)]
    public void GraphCreationTestDiastolic(int diastolic, double predictedPosition)
    {
        var graph = new BloodPressure();
        {
            graph.Diastolic = diastolic;
        }
        var result = graph.DiastolicChart;
        Assert.Equal(predictedPosition, result, 2);
    }
}