using System.Net;
using System.Net.Http.Json;

namespace WeatherReport.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class WeatherReportApiTests
{
    private readonly HttpClient _client;

    public WeatherReportApiTests(ApiFactory factory) => _client = factory.CreateClient();

    private async Task<int> CreateDistrictAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/District", new { title = "Filter", latitude = "1", longitude = "2" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Created>())!.Id;
    }

    private async Task AddReportAsync(int districtId, DateTime recordedAtUtc)
    {
        var response = await _client.PostAsJsonAsync("/api/WeatherReport", new
        {
            districtId,
            weatherId = 800,
            main = "Clear",
            description = "clear sky",
            icon = "01d",
            temp = 20.5f,
            recordedAtUtc
        });
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Time_range_filter_is_inclusive_and_scoped_to_district()
    {
        var district = await CreateDistrictAsync();
        var other = await CreateDistrictAsync();
        var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var day = 0; day < 5; day++)
        {
            await AddReportAsync(district, start.AddDays(day));
        }
        await AddReportAsync(other, start.AddDays(2));

        var from = Uri.EscapeDataString(start.AddDays(1).ToString("O"));
        var to = Uri.EscapeDataString(start.AddDays(3).ToString("O"));
        var page = await _client.GetFromJsonAsync<Page<Report>>(
            $"/api/WeatherReport?districtId={district}&from={from}&to={to}&pageSize=10");

        Assert.Equal(3, page!.TotalCount);
        Assert.All(page.Items, r => Assert.Equal(district, r.DistrictId));
        Assert.Equal(page.Items.OrderByDescending(r => r.RecordedAtUtc), page.Items);
    }

    [Fact]
    public async Task Inverted_range_is_rejected()
    {
        var from = Uri.EscapeDataString(new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc).ToString("O"));
        var to = Uri.EscapeDataString(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc).ToString("O"));

        var response = await _client.GetAsync($"/api/WeatherReport?from={from}&to={to}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Last_page_has_no_next()
    {
        var district = await CreateDistrictAsync();
        for (var i = 0; i < 3; i++)
        {
            await AddReportAsync(district, new DateTime(2024, 6, 1 + i, 0, 0, 0, DateTimeKind.Utc));
        }

        var page = await _client.GetFromJsonAsync<Page<Report>>($"/api/WeatherReport?districtId={district}&pageIndex=2&pageSize=2");

        Assert.Single(page!.Items);
        Assert.False(page.HasNext);
        Assert.True(page.HasPrev);
    }
}
