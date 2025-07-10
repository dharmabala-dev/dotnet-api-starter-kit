using APIStarterX.Data;
using APIStarterX.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIStarterX.Controllers.v2
{
    [Route("api/v{version:apiVersion}/audit")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class AuditLogController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuditLogController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/AuditLog
        [HttpGet("logs")]
        public async Task<ActionResult<IEnumerable<AuditLogModel>>> GetAuditLogs()
        {
            return await _context.AuditLogs.ToListAsync();
        }
    }
}
