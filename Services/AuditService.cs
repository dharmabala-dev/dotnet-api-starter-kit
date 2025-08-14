using ApiStarterX.Data;
using ApiStarterX.Models;
using System.Threading.Tasks;

namespace ApiStarterX.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _ctx;
        public AuditService(AppDbContext ctx) => _ctx = ctx;

        public async Task LogAsync(string userName, string action, string entityName, string entityId, string details = null)
        {
            var log = new AuditLogModel
            {
                UserName = userName,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details
            };
            await _ctx.AuditLogs.AddAsync(log);
            await _ctx.SaveChangesAsync();
        }
    }
}
