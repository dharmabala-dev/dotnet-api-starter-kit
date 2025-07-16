using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIStarterX.Controllers.v2
{
    [Route("api/v{version:apiVersion}/audit")]
    [ApiController]
    [Authorize(Policy = "Admin")]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        // GET: api/AuditLog
        [HttpGet("logs")]
        public async Task<ActionResult<IEnumerable<AuditLogModel>>> GetAuditLogs()
        {
            var logs = await _auditService.GetAllLogsAsync();
            return Ok(logs);
        }
    }
}
