using System.Globalization;
using Application.DistrictDetails.Parsing;

namespace WeatherReport.IntegrationTests;

public sealed class DistrictXmlParserTests
{
    private static MemoryStream Sheet(string rows, string prolog = "") => new(System.Text.Encoding.UTF8.GetBytes(
        "<?xml version=\"1.0\"?>\n" + prolog +
        "<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">" +
        $"<Worksheet ss:Name=\"Table1\"><Table>{rows}</Table></Worksheet></Workbook>"));

    private static string Row(params string[] cells) =>
        "<Row>" + string.Concat(cells.Select(c => $"<Cell><Data ss:Type=\"String\">{c}</Data></Cell>")) + "</Row>";

    [Fact]
    public async Task Parses_rows_and_skips_header()
    {
        using var xml = Sheet(Row("Id", "Title", "Latitude", "Longitude") + Row("1", "Baku", "40.4093", "49.8671"));

        var rows = await DistrictXmlParser.ParseAsync(xml);

        var row = Assert.Single(rows);
        Assert.Equal(new ParsedDistrictRow(1, "Baku", "40.4093", "49.8671"), row);
    }

    [Fact]
    public async Task Coordinates_are_culture_invariant()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            using var xml = Sheet(Row("2", "Ganja", "40.6828", "46.3606"));
            var rows = await DistrictXmlParser.ParseAsync(xml);
            Assert.Equal("40.6828", rows[0].Latitude);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData("1", "Baku", "91", "49")]
    [InlineData("1", "Baku", "40", "181")]
    [InlineData("1", "Baku", "north", "49")]
    [InlineData("0", "Baku", "40", "49")]
    [InlineData("1", "", "40", "49")]
    public async Task Rejects_invalid_rows(string id, string title, string lat, string lon)
    {
        using var xml = Sheet(Row("5", "Seed", "10", "10") + Row(id, title, lat, lon));

        await Assert.ThrowsAsync<FormatException>(() => DistrictXmlParser.ParseAsync(xml));
    }

    [Fact]
    public async Task Rejects_doctype_declarations()
    {
        var prolog = "<!DOCTYPE Workbook [<!ENTITY x \"boom\">]>\n";
        using var xml = Sheet(Row("1", "&x;", "10", "10"), prolog);

        await Assert.ThrowsAsync<FormatException>(() => DistrictXmlParser.ParseAsync(xml));
    }

    [Fact]
    public async Task Rejects_wrong_cell_count()
    {
        using var xml = Sheet(Row("1", "Baku", "40"));

        await Assert.ThrowsAsync<FormatException>(() => DistrictXmlParser.ParseAsync(xml));
    }
}
