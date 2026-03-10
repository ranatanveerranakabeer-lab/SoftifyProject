using ERPSoftifyApplication.DomainLayer;
using ERPSoftifyApplication.DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPSoftifyApplicatione.ApplicationLayer.Interface
{
    public interface ITenantService
    {
        Task<ResponseDataModel<TenantSetting>> CreateTenantSettingAsync(TenantSetting TenantSetting, CancellationToken cancellationToken);

        Task<ResponseDataModel<List<TenantSetting>>> GetAllTenantSettingsAsync(CancellationToken cancellationToken);

        Task<ResponseDataModel<TenantSetting>> GetTenantSettingByIdAsync(int id, CancellationToken cancellationToken);

        Task<ResponseDataModel<TenantSetting>> UpdateTenantSettingAsync(int id, TenantSetting TenantSetting, CancellationToken cancellationToken);

        Task<ResponseDataModel<bool>> DeleteTenantSettingAsync(int id, CancellationToken cancellationToken);
    }
}
