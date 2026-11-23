using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StelexarasApp.API.Controllers.PeopleControllers;

[ApiController]
[Route("Children")]
public class ChildrenController(IChildrenService childService) : ControllerBase
{
    private readonly IChildrenService _childService = childService;

    [HttpGet("Children")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> GetChildrenAsync([FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenInService(null, childQueryParameters);
        return Ok(children);
    }

    [HttpGet("SearchByName/{name}")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> SearchChildrenByName(string name, [FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenByNameInService(name, childQueryParameters);
        return Ok(children);
    }

    [HttpGet("Kataskinotes")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> GetKataskinotes([FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenInService(ChildType.Kataskinotis, childQueryParameters);
        return Ok(children);
    }

    [HttpGet("Ekpaideuomenoi")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> GetEkpaideuomenoi([FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenInService(ChildType.Ekpaideuomenos, childQueryParameters);
        return Ok(children);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ChildResponse>> GetChild(int id, [FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _childService.GetChildByIdInService(id, childQueryParameters);
        if (result.IsFailed)
            return NotFound(result.Errors.First().Message);

        return result.Value;
    }

    [HttpGet("{name}")]
    public async Task<ActionResult<ChildResponse>> GetChildByName(string name, [FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _childService.GetChildByNameInService(name, childQueryParameters);
        if (result.IsFailed)
            return NotFound(result.Errors.First().Message);

        return result.Value;
    }

    [HttpGet("Koinotita/ById/{id:int}")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> GetChildrenByKoinotitaId(int id, [FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenByKoinotitaIdInService(id, childQueryParameters);
        if (children == null)
            return NotFound();

        return Ok(children);
    }

    [HttpGet("Koinotita/ByName/{name}")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> GetChildrenByKoinotitaName(string name, [FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenByKoinotitaNameInService(name, childQueryParameters);
        if (children == null)
            return NotFound();

        return Ok(children);
    }

    [HttpGet("BySkiniId/{id:int}")]
    public async Task<ActionResult<IEnumerable<ChildResponse>>> GetChildrenBySkiniId(int id, [FromQuery] ChildQueryParameters childQueryParameters)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var children = await _childService.GetChildrenBySkiniIdInService(id, childQueryParameters);

        return Ok(children);
    }

    [HttpPost]
    public async Task<ActionResult> PostChild([FromBody] CreateChildRequest CreateChildRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);


        var result = await _childService.CreateChildInService(CreateChildRequest);

        if (result.IsFailed)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok();
    }

    [Authorize]
    [HttpPut("Paidi/{id:int}")]
    public async Task<ActionResult> UpdateChild(int id, [FromBody] UpdateChildRequest request)
    {
        var result = await _childService.UpdateChildInService(id, request);

        if (!result.IsSuccess)
            return BadRequest(result.Errors.Select(e => e.Message));

        return Ok();
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteChild(int id)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var result = await _childService.DeleteChildInService(id);
        if (result.IsSuccess == false)
            return BadRequest(result.Errors.Select(e => e.Message));
        return Ok();
    }
}
