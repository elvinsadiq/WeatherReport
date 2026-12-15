using Application.DistrictDetails.Commands.Request;
using Application.DistrictDetails.Commands.Response;
using Application.DistrictDetails.Parsing;
using Domain.Entities;
using Domain.IRepositories;
using MediatR;

namespace Application.DistrictDetails.Handlers.CommandHandlers
{
    public class UploadDistrictCommandHandler : IRequestHandler<UploadDistrictCommandRequest, UploadDistrictCommandResponse>
    {
        private readonly IDistrictRepository _repository;

        public UploadDistrictCommandHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<UploadDistrictCommandResponse> Handle(
            UploadDistrictCommandRequest request,
            CancellationToken cancellationToken)
        {
            if (request.XmlData is null || request.XmlData.Length == 0)
            {
                throw new ArgumentException("An XML file is required.", nameof(request.XmlData));
            }

            if (request.XmlData.Length > DistrictXmlParser.MaxFileSizeBytes)
            {
                throw new ArgumentException(
                    $"XML file exceeds the {DistrictXmlParser.MaxFileSizeBytes / (1024 * 1024)} MB limit.",
                    nameof(request.XmlData));
            }

            await using var stream = request.XmlData.OpenReadStream();
            var rows = await DistrictXmlParser.ParseAsync(stream, cancellationToken);

            if (rows.Count == 0)
            {
                return new UploadDistrictCommandResponse
                {
                    IsSuccess = true,
                    InsertedCount = 0,
                    UpdatedCount = 0
                };
            }

            var distinctIds = rows.Select(r => r.Id).Distinct().ToArray();
            var existingById = await _repository.GetTrackedByIdsAsync(distinctIds, cancellationToken);

            var insertedById = new Dictionary<int, District>();
            var updatedIds = new HashSet<int>();

            foreach (var row in rows)
            {
                if (existingById.TryGetValue(row.Id, out var existing))
                {
                    // Mutate the tracked instance in place so EF Core does not attach a conflicting duplicate.
                    existing.Title = row.Title;
                    existing.Latitude = row.Latitude;
                    existing.Longitude = row.Longitude;
                    updatedIds.Add(row.Id);
                }
                else if (insertedById.TryGetValue(row.Id, out var pending))
                {
                    pending.Title = row.Title;
                    pending.Latitude = row.Latitude;
                    pending.Longitude = row.Longitude;
                }
                else
                {
                    var district = new District
                    {
                        Id = row.Id,
                        Title = row.Title,
                        Latitude = row.Latitude,
                        Longitude = row.Longitude
                    };
                    await _repository.AddAsync(district, cancellationToken);
                    insertedById[row.Id] = district;
                }
            }

            await _repository.SaveChangesAsync(cancellationToken);

            return new UploadDistrictCommandResponse
            {
                IsSuccess = true,
                InsertedCount = insertedById.Count,
                UpdatedCount = updatedIds.Count
            };
        }
    }
}