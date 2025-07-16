using APIStarterX.Data;
using APIStarterX.Models;
using Microsoft.EntityFrameworkCore;

namespace APIStarterX.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _context;
        public AuditService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<AuditLogModel> CreateLogAsync(AuditLogModel auditLogModel)
        {
            var lastLog = await _context.AuditLogs.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
            if (lastLog == null)
            {
                auditLogModel.Id = 1;
            }
            else
            {
                auditLogModel.Id = lastLog.Id + 1;
            }
            _context.AuditLogs.Add(auditLogModel);
            await _context.SaveChangesAsync();
            return auditLogModel;
        }

        public async Task<IEnumerable<AuditLogModel>> GetAllLogsAsync()
        {
            return await _context.AuditLogs.ToListAsync();
        }
    }
}
