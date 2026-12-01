using Mehmansara.Dtos;
using System.Threading.Tasks;

namespace Mehmansara.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardDto> GetDashboardDataAsync();
        Task<decimal> GetTotalCommissionAsync();
        Task<bool> PayCommissionAsync(string adminPhoneNumber);
    }
}