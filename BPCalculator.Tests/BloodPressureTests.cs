using Xunit;
using BPCalculator;

namespace BPCalculator.Tests;
public class BPCalculatorTests
{
    [Theory]
    //This is for low blood pressure
    [InlineData(80, 50, "Low")]
    [InlineData(89, 59, "Low")]
    [InlineData(70, 40, "Low")]

    //This is for ideal blood pressure
    [InlineData(89,  60, "Ideal")]
    [InlineData(90, 59, "Ideal")]
    [InlineData(90,  60, "Ideal")]
    [InlineData(100, 60, "Ideal")]
    [InlineData(119, 79, "Ideal")]

    //This is for pre-high blood pressure
    [InlineData(119, 80, "PreHigh")]
    [InlineData(120, 79, "PreHigh")]
    [InlineData(120, 80, "PreHigh")]
    [InlineData(125, 85, "PreHigh")]
    [InlineData(139, 89, "PreHigh")]

    //This is for high blood pressure
    [InlineData(140, 90, "High")]
    [InlineData(140, 91, "High")]
    [InlineData(150, 90, "High")]
    [InlineData(115, 95, "High")]


    public void BloodPressureClassificationTest(int systolic, int diastolic, string expectedClassification)
    {
        {
            // This will allow us to read the systolic and diastolic values and classify them into the correct category
            var calculator = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            // Gets the data in the Bloodpressure.cs file  
            var result = calculator.Category.ToString();

            // Confirms that the test is okay
            Assert.Equal(expectedClassification, result);
        }
    }
}
