using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace Application.DistrictDetails.Parsing
{
    public sealed record ParsedDistrictRow(int Id, string Title, string Latitude, string Longitude);

    public static class DistrictXmlParser
    {
        public const long MaxFileSizeBytes = 5 * 1024 * 1024;
        private const int MaxTitleLength = 100;
        private static readonly XNamespace SpreadsheetNs = "urn:schemas-microsoft-com:office:spreadsheet";

        public static async Task<IReadOnlyList<ParsedDistrictRow>> ParseAsync(
            Stream xmlStream,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(xmlStream);

            // Prohibit DTDs and external resolution to prevent XXE and entity expansion payloads.
            var settings = new XmlReaderSettings
            {
                Async = true,
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersFromEntities = 1024,
                MaxCharactersInDocument = MaxFileSizeBytes
            };

            XDocument document;
            try
            {
                using var reader = XmlReader.Create(xmlStream, settings);
                document = await XDocument.LoadAsync(reader, LoadOptions.None, cancellationToken);
            }
            catch (XmlException ex)
            {
                throw new FormatException($"Invalid XML document: {ex.Message}", ex);
            }

            if (document.Root is null || document.Root.Name != SpreadsheetNs + "Workbook")
            {
                throw new FormatException("XML root element must be <ss:Workbook>.");
            }

            var worksheet = document.Root
                .Elements(SpreadsheetNs + "Worksheet")
                .FirstOrDefault(w => (string?)w.Attribute(SpreadsheetNs + "Name") == "Table1")
                ?? throw new FormatException("Worksheet 'Table1' was not found.");

            var table = worksheet.Element(SpreadsheetNs + "Table")
                ?? throw new FormatException("Worksheet 'Table1' does not contain a <ss:Table> element.");

            var rows = new List<ParsedDistrictRow>();
            var rowIndex = 0;

            foreach (var rowElement in table.Elements(SpreadsheetNs + "Row"))
            {
                rowIndex++;
                var cells = rowElement
                    .Elements(SpreadsheetNs + "Cell")
                    .Elements(SpreadsheetNs + "Data")
                    .Select(d => d.Value.Trim())
                    .ToList();

                if (cells.Count == 0)
                {
                    continue;
                }

                if (cells.Count != 4)
                {
                    throw new FormatException($"Row {rowIndex} must contain 4 cells (Id, Title, Latitude, Longitude).");
                }

                if (rowIndex == 1
                    && !TryParsePositiveId(cells[0], out _)
                    && !TryParseCoordinate(cells[2], -90, 90, out _)
                    && !TryParseCoordinate(cells[3], -180, 180, out _))
                {
                    continue;
                }

                if (!TryParsePositiveId(cells[0], out var id))
                {
                    throw new FormatException($"Row {rowIndex} contains an invalid district Id '{cells[0]}'.");
                }

                var title = cells[1];
                if (string.IsNullOrWhiteSpace(title) || title.Length > MaxTitleLength)
                {
                    throw new FormatException($"Row {rowIndex} Title must be between 1 and {MaxTitleLength} characters.");
                }

                if (!TryParseCoordinate(cells[2], -90, 90, out var latitude))
                {
                    throw new FormatException($"Row {rowIndex} contains an invalid Latitude '{cells[2]}'.");
                }

                if (!TryParseCoordinate(cells[3], -180, 180, out var longitude))
                {
                    throw new FormatException($"Row {rowIndex} contains an invalid Longitude '{cells[3]}'.");
                }

                rows.Add(new ParsedDistrictRow(
                    id,
                    title,
                    latitude.ToString(CultureInfo.InvariantCulture),
                    longitude.ToString(CultureInfo.InvariantCulture)));
            }

            return rows;
        }

        private static bool TryParsePositiveId(string value, out int id)
        {
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out id) && id > 0;
        }

        private static bool TryParseCoordinate(string value, double min, double max, out double coordinate)
        {
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out coordinate)
                && double.IsFinite(coordinate)
                && coordinate >= min
                && coordinate <= max;
        }
    }
}
