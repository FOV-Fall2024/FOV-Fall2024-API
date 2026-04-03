using FOV.Domain.ElasticEntities;
using FOV.Infrastructure.Elastic.IService;
using FOV.Presentation.Infrastructure.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FOV.Presentation.Controllers.V1;

[Authorize(Roles = Role.Administrator)]
public class TestELkController : DefaultController
{
    private readonly ILogger<TestELkController> _logger;
    private readonly IUserElasticService _userElasticService;
    private readonly AppSecuritySettings _appSecuritySettings;

    public TestELkController(
        ILogger<TestELkController> logger,
        IUserElasticService userElasticService,
        IOptions<AppSecuritySettings> appSecuritySettings)
    {
        _userElasticService = userElasticService;
        _logger = logger;
        _appSecuritySettings = appSecuritySettings.Value;
    }

    [HttpPost("create-index")]
    public async Task<IActionResult> CreateIndex(string indexName)
    {
        EnsureMaintenanceEndpointsEnabled();

        if (string.IsNullOrWhiteSpace(indexName))
        {
            return BadRequest("Index name is required.");
        }

        await _userElasticService.CreateIndexIfNotExitsAsync(indexName);
        return Created();
    }

    [HttpPost("add-user")]
    public async Task<IActionResult> AddUser([FromBody] UserDomain user)
    {
        EnsureMaintenanceEndpointsEnabled();
        var result = await _userElasticService.AddOrUpdate(user);
        return result ? Ok() : BadRequest();
    }

    [HttpPost("update-user")]
    public async Task<IActionResult> UpdateUser([FromBody] UserDomain user)
    {
        EnsureMaintenanceEndpointsEnabled();
        var result = await _userElasticService.AddOrUpdate(user);
        return result ? Ok() : BadRequest();
    }

    [HttpGet("get-user/{key}")]
    public async Task<IActionResult> GetUser(string key)
    {
        EnsureMaintenanceEndpointsEnabled();
        var user = await _userElasticService.Get(key);
        return user != null ? Ok(user) : NotFound();
    }

    [HttpGet("get-all-users")]
    public async Task<IActionResult> GetUsers()
    {
        EnsureMaintenanceEndpointsEnabled();
        var user = await _userElasticService.GetAll();
        return user != null ? Ok(user) : NotFound();
    }

    [HttpDelete("delete-user/{key}")]
    public async Task<IActionResult> DeleteUser(string key)
    {
        EnsureMaintenanceEndpointsEnabled();
        var result = await _userElasticService.Remove(key);
        return result != null ? Ok("Deleted Successfully") : NotFound();
    }

    private void EnsureMaintenanceEndpointsEnabled()
    {
        if (_appSecuritySettings.EnableElasticMaintenanceEndpoints)
        {
            return;
        }

        _logger.LogWarning("Attempt to access disabled elastic maintenance endpoint.");
        throw new InvalidOperationException("Elastic maintenance endpoints are disabled.");
    }
}
