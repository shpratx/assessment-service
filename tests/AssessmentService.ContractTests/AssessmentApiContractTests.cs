using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AssessmentService.ContractTests;

public class AssessmentApiContractTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Assess_ReturnsExpectedSchema()
    {
        var appId = Guid.NewGuid();
        var response = await _client.PostAsJsonAsync($"/applications/{appId}/assess",
            new { nationalId = "1234567890", employer = "ARAMCO", latitude = 24.7, longitude = 46.7, region = "Riyadh", monthlyIncome = 15000 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");
        data.GetProperty("id").GetString().Should().NotBeNullOrEmpty();
        data.GetProperty("applicationId").GetString().Should().NotBeNullOrEmpty();
        data.GetProperty("citcVerification").GetProperty("status").GetString().Should().NotBeNullOrEmpty();
        data.GetProperty("geoVerification").GetProperty("status").GetString().Should().NotBeNullOrEmpty();
        data.GetProperty("simahCheck").GetProperty("score").GetInt32().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Assess_DecisionFieldsPresent()
    {
        var appId = Guid.NewGuid();
        var response = await _client.PostAsJsonAsync($"/applications/{appId}/assess",
            new { nationalId = "1234567890", employer = "ARAMCO", latitude = 24.7, longitude = 46.7, region = "Riyadh", monthlyIncome = 15000 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var decision = body.GetProperty("data").GetProperty("decision");
        decision.GetProperty("outcome").GetString().Should().NotBeNullOrEmpty();
        decision.GetProperty("reason").GetString().Should().NotBeNullOrEmpty();
        decision.GetProperty("decidedAt").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be("Healthy");
        body.GetProperty("timestamp").GetString().Should().NotBeNullOrEmpty();
    }
}
