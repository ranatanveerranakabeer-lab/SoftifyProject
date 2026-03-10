using ERPSoftifyApplication.DomainLayer.Entities;
using ERPSoftifyApplicatione.ApplicationLayer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPSoftifyApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController : ControllerBase
    {
        private readonly ITenantService _Service;

        public TenantController(ITenantService Service)
        {
            _Service = Service;
        }

        [HttpPost("createTenantSetting")]
        public async Task<IActionResult> Create([FromBody] TenantSetting TenantSetting, CancellationToken cancellationToken)
        {
            var result = await _Service.CreateTenantSettingAsync(TenantSetting, cancellationToken);
            return Ok(result);
        }

        [HttpGet("getTenantSetting")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _Service.GetAllTenantSettingsAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _Service.GetTenantSettingByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TenantSetting TenantSetting, CancellationToken cancellationToken)
        {
            var result = await _Service.UpdateTenantSettingAsync(id, TenantSetting, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _Service.DeleteTenantSettingAsync(id, cancellationToken);
            return Ok(result);
        }
    }
}
