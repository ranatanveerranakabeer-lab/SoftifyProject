using ERPSoftifyApplication.DomainLayer;
using ERPSoftifyApplication.DomainLayer.Entities;
using ERPSoftifyApplication.DomainLayer.Interface;
using ERPSoftifyApplicatione.ApplicationLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPSoftifyApplicatione.ApplicationLayer.Services
{
    public class TenantService:ITenantService
    {
        private readonly ITenantInterface _tenantRepository;

        public TenantService(ITenantInterface Repotenantsitory)
        {
            _tenantRepository = Repotenantsitory;
        }

        public async Task<ResponseDataModel<TenantSetting>> CreateTenantSettingAsync(
            TenantSetting TenantSetting,
            CancellationToken cancellationToken)
        {
            //TenantSetting.CreatedAt = DateTime.UtcNow;

            var result = await _tenantRepository.CreateAsync(TenantSetting, cancellationToken);

            return ResponseDataModel<TenantSetting>.SuccessResponse(result, "TenantSetting created successfully");
        }

        public async Task<ResponseDataModel<List<TenantSetting>>> GetAllTenantSettingsAsync(
            CancellationToken cancellationToken)
        {
            var result = await _tenantRepository.GetAllAsync(cancellationToken);

            return ResponseDataModel<List<TenantSetting>>.SuccessResponse(result);
        }

        public async Task<ResponseDataModel<TenantSetting>> GetTenantSettingByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var TenantSetting = await _tenantRepository.GetByIdAsync(id, cancellationToken);

            if (TenantSetting == null)
                return ResponseDataModel<TenantSetting>.FailureResponse("TenantSetting not found");

            return ResponseDataModel<TenantSetting>.SuccessResponse(TenantSetting);
        }

        public async Task<ResponseDataModel<TenantSetting>> UpdateTenantSettingAsync(
            int id,
            TenantSetting TenantSetting,
            CancellationToken cancellationToken)
        {
            var existing = await _tenantRepository.GetByIdAsync(id, cancellationToken);

            if (existing == null)
                return ResponseDataModel<TenantSetting>.FailureResponse("TenantSetting not found");

            existing.Name = TenantSetting.Name;
           
            


            var updated = await _tenantRepository.UpdateAsync(existing, cancellationToken);

            return ResponseDataModel<TenantSetting>.SuccessResponse(updated, "TenantSetting updated successfully");
        }

        public async Task<ResponseDataModel<bool>> DeleteTenantSettingAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var exists = await _tenantRepository.GetByIdAsync(id, cancellationToken);

            if (exists == null)
                return ResponseDataModel<bool>.FailureResponse("TenantSetting not found");

            var deleted = await _tenantRepository.DeleteAsync(id, cancellationToken);

            return ResponseDataModel<bool>.SuccessResponse(deleted, "TenantSetting deleted successfully");
        }

    }
}
