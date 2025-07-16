using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface IAuditService
    {
        Task<AuditLogModel> CreateLogAsync(AuditLogModel log);

        Task<IEnumerable<AuditLogModel>> GetAllLogsAsync();
    }
}
