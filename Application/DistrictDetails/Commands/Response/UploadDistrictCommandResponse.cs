namespace Application.DistrictDetails.Commands.Response
{
    public class UploadDistrictCommandResponse
    {
        public bool IsSuccess { get; set; }
        public int InsertedCount { get; set; }
        public int UpdatedCount { get; set; }
    }
}