using APIStarterX.Models;

namespace APIStarterX.Services
{
    public interface IAuditLogService
    {
        Task<AuditLogModel> CreateLogAsync(AuditLogModel log);
    }
}
