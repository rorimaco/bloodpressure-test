using Xunit;
using BPCalculator.Pages;
using BPCalculator;

namespace BPCalculator.Tests;

//Here we are checking for blood pressure model and its validation
public class BloodPressureModelTests
{
    //This is the dataset that we will be using for our test method
    [Theory]
    [InlineData(90, 90, false)]
    [InlineData(80, 90, false)]
    [InlineData(100, 60, true)]
    [InlineData(120, 80, true)]
    [InlineData(150, 95, true)]

    public void BloodPressureModelTest(
     int systolic, int diastolic, bool expected )
    {
        //We then use the dataset above and assign them to the model
        var model = new BloodPressureModel();
        model.BP = new BloodPressure
        {
            Systolic = systolic,
            Diastolic = diastolic
        };
        //This is the simultation of the results
        model.OnPost();
        Assert.Equal(expected, model.ModelState.IsValid);
    }
}