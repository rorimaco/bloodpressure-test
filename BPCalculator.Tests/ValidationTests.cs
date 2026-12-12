using Xunit;
using BPCalculator;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BPCalculator.Tests;

public class ValidationTests
{
    //Because we are doing Validation Tests either it will be true or false
    [Theory]
    [InlineData(70, 40, true)]
    [InlineData(190, 100, true)]
    [InlineData(120, 80, true)]
    [InlineData(69, 60, false)]
    [InlineData(191, 80, false)]
    [InlineData(120, 39, false)]
    [InlineData(150, 101, false)]

    //We will be using these systolic, diastolic as parameters for our test method
    public static void BloodPressureValidationTest(
        int systolicTest, int diastolicTest, bool validationCheck)
    {
        var errors = new List<ValidationResult>(); //In case there are edge cases
        var calculator = new BloodPressure // If there are no errors and passes
        {
            Systolic = systolicTest,
            Diastolic = diastolicTest
        };
        var proivsionalResults = new ValidationContext(calculator);
        //This will be the tool that will be used for validation tests  
        var finalResults = Validator.TryValidateObject(
            calculator, proivsionalResults, errors, true); 
        Assert.Equal(validationCheck, finalResults);
    }
}