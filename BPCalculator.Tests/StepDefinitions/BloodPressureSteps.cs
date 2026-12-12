using Reqnroll;
using Xunit;
using BPCalculator;

namespace BPCalculator.Tests;

[Binding]
public class BloodPressureSteps
{
    public BloodPressure bloodPressureData = new BloodPressure();
    public string diagnosis = "";

    [Given("The systolic pressure is {int}")]
    public void SystolicPressure(int systolicData)
    {
        bloodPressureData.Systolic = systolicData;
    }

    [Given("The diastolic pressure is {int}")]
    public void DiastolicPressure(int diastolicData)
    {
        bloodPressureData.Diastolic = diastolicData;
    }

    [When("The calculation is performed")]
    public void diagnosisResult()
    {
        diagnosis = bloodPressureData.Category.ToString();
    }

    [Then("the result should be {string}")]
    public void finalResult(string expected)
    {
        Assert.Equal(expected, diagnosis);
    }
}