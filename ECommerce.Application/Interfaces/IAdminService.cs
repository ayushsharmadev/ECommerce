using ECommerce.Application.DTOs.Admin;

namespace ECommerce.Application.Interfaces;

public interface IAdminService
{
    Task<DashboardDto> GetDashboardAsync();
}