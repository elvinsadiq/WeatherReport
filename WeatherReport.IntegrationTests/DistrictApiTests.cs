using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace WeatherReport.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class DistrictApiTests
{
    private readonly HttpClient _client;

    public DistrictApiTests(ApiFactory factory) => _client = factory.CreateClient();

    private static MultipartFormDataContent Upload(string rows)
    {
        var xml = $"""
            <?xml version="1.0"?>
            <Workbook xmlns="urn:schemas-microsoft-com:office:spreadsheet" xmlns:ss="urn:schemas-microsoft-com:office:spreadsheet">
              <Worksheet ss:Name="Table1"><Table>{rows}</Table></Worksheet>
            </Workbook>
            """;
        var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(xml)), "XmlData", "districts.xml");
        return form;
    }

    private static string Row(int id, string title, string lat, string lon) =>
        $"<Row><Cell><Data ss:Type=\"Number\">{id}</Data></Cell><Cell><Data ss:Type=\"String\">{title}</Data></Cell>" +
        $"<Cell><Data ss:Type=\"String\">{lat}</Data></Cell><Cell><Data ss:Type=\"String\">{lon}</Data></Cell></Row>";

    [Fact]
    public async Task Reupload_updates_existing_districts_without_tracking_conflict()
    {
        var first = await _client.PostAsync("/api/District/upload", Upload(Row(9001, "Old", "10.5", "20.5")));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var firstBody = await first.Content.ReadFromJsonAsync<UploadResult>();
        Assert.Equal(1, firstBody!.InsertedCount);

        var second = await _client.PostAsync(
            "/api/District/upload",
            Upload(Row(9001, "Renamed", "11.5", "21.5") + Row(9002, "Fresh", "12.5", "22.5") + Row(9002, "Fresh Again", "12.5", "22.5")));

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var secondBody = await second.Content.ReadFromJsonAsync<UploadResult>();
        Assert.Equal(1, secondBody!.InsertedCount);
        Assert.Equal(1, secondBody.UpdatedCount);

        var fetched = await _client.GetFromJsonAsync<District>("/api/District/9001");
        Assert.Equal("Renamed", fetched!.Title);
        Assert.Equal("11.5", fetched.Latitude);
    }

    [Fact]
    public async Task Malformed_upload_returns_problem_details()
    {
        var response = await _client.PostAsync("/api/District/upload", Upload(Row(1, "Bad", "999", "20")));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Upload_without_file_is_rejected()
    {
        var response = await _client.PostAsync("/api/District/upload", new MultipartFormDataContent());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Pagination_reports_totals_and_navigation_flags()
    {
        for (var i = 0; i < 5; i++)
        {
            var created = await _client.PostAsJsonAsync("/api/District", new { title = $"Paged {i}", latitude = "1", longitude = "2" });
            created.EnsureSuccessStatusCode();
        }

        var page = await _client.GetFromJsonAsync<Page<District>>("/api/District?pageIndex=1&pageSize=2");

        Assert.Equal(2, page!.Items.Count);
        Assert.True(page.TotalCount >= 5);
        Assert.True(page.HasNext);
        Assert.False(page.HasPrev);
        Assert.Equal((int)Math.Ceiling(page.TotalCount / 2d), page.TotalPage);
    }

    [Theory]
    [InlineData("pageIndex=0")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=101")]
    public async Task Out_of_range_paging_is_rejected(string query)
    {
        var response = await _client.GetAsync($"/api/District?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_district_returns_404_problem()
    {
        var response = await _client.GetAsync("/api/District/987654");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
