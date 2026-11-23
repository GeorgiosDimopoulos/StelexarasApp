using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StelexarasApp.API.Controllers.PeopleControllers;

[ApiController]
[Route("[controller]")]
public class StelexiController(IStaffService staffService) : ControllerBase
{
    private readonly IStaffService _staffService = staffService;

    [HttpGet()]
    public async Task<ActionResult<StaffResponse>> GetStelexi(Thesi? thesi,[FromQuery] StaffQueryParameters StaffQueryParameters)
    {
        var result = await _staffService.GetStaff(thesi, StaffQueryParameters);
        if (result is null)
            return NotFound();
        return Ok(result);    
    }

    [HttpGet("StelexiAnaXwro")]
    public async Task<ActionResult<StaffResponse>> GetStelexiByXwro(string PlaceName, [FromQuery] StaffQueryParameters StaffQueryParameters)
    {
        var result = await _staffService.GetStaffByPlace(PlaceName, StaffQueryParameters);
        return Ok(result);
    }

    [HttpGet("StelexosByName")]
    public async Task<ActionResult<StaffResponse>> GetStelexosByName(Thesi thesi, string name, [FromQuery] StaffQueryParameters StaffQueryParameters)
    {
        var result = await _staffService.GetStaffByName(thesi, name, StaffQueryParameters);
        return Ok(result);
    }

    [HttpGet("Stelexos/{id:int}")]
    public async Task<ActionResult<StaffResponse>> GetStelexosById(Thesi thesi, int id, [FromQuery] StaffQueryParameters StaffQueryParameters)
    {
        var result = await _staffService.GetStaffById(thesi, id, StaffQueryParameters);
        if (result.IsFailed)
            return NotFound();
        return Ok(result.Value);
    }

    [Authorize]
    [HttpPost("Stelexos")]
    public async Task<ActionResult> PostStelexos([FromBody] CreateStaffRequest request)
    {
        var result = await _staffService.CreateStaff(request);
        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));
        return Ok();
    }

    [Authorize]
    [HttpPut("Stelexos/{id:int}")]
    public async Task<ActionResult> UpdateStelexos(int id, [FromBody] UpdateStaffRequest request)
    {
        var result = await _staffService.UpdateStaff(id, request);
        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));
        return Ok();
    }

    [Authorize]
    [HttpDelete("Stelexos/{id:int}")]
    public async Task<ActionResult> DeleteStelexos(int id)
    {
        var result = await _staffService.DeleteStaff(id);
        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));
        return Ok();
    }
}