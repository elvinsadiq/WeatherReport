namespace WeatherReport.IntegrationTests;

public sealed record Created(int Id);

public sealed record UploadResult(bool IsSuccess, int InsertedCount, int UpdatedCount);

public sealed record District(int Id, string Title, string Latitude, string Longitude);

public sealed record Report(int Id, int DistrictId, DateTime RecordedAtUtc);

public sealed record Page<T>(
    List<T> Items,
    int PageIndex,
    int PageSize,
    int TotalCount,
    int TotalPage,
    bool HasNext,
    bool HasPrev);
