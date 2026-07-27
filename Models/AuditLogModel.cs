namespace APIStarterX.Models
{
    public class AuditLogModel
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public RequestInfo RequestInfo {  get; set; } = new RequestInfo();
        public ResponseInfo ResponseInfo { get; set; } = new ResponseInfo();
        public DateTime? CreatedAt { get; set; }
    }

    public class RequestInfo
    {
        public string Method { get; set; }
        public string Path { get; set; }
        public string Query { get; set;}
    }

    public class ResponseInfo
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
    }
}
