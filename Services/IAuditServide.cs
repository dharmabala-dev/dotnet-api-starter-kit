using System.Threading.Tasks;

namespace ApiStarterX.Services
{
    public interface IAuditService
    {
        Task LogAsync(string userName, string action, string entityName, string entityId, string details = null);
    }
}
