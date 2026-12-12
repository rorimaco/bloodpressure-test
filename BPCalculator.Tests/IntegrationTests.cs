using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BPCalculator.Tests;

public class IntegrationTests
{
    [Theory]
    [InlineData("/")]
    [InlineData("/Privacy")]
    [InlineData("/Error")]
    public async Task PageLoadingTest(string page)
    {
        var factory = new WebApplicationFactory<Program>(); //Preparation of testing tool
        var HTTPclient = factory.CreateClient(); //The HTTP client 
        var getResponse = await HTTPclient.GetAsync(page); //Now we push it to the HTTP
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }
}