using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Unova.API.Controllers.Common;
using Unova.App.Contracts;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;

namespace Unova.API.Controllers;

[Route("api/locations")]
public class LocationController : UnovaController
{
    private readonly ILocationService _locationService;

    public LocationController(ILocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationReadDto>>> GetAll() =>
        Ok(await _locationService.GetAll());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LocationReadDto>> GetById(int id) =>
        Ok(await _locationService.GetByID(id));

    [HttpGet("detail/{id:int}")]
    public async Task<ActionResult<LocationDetailDto>> GetDetail(int id) =>
        Ok(await _locationService.GetDetail(id));

    [Authorize(Policy = "admin")]
    [HttpPost]
    public async Task<ActionResult<LocationReadDto>> Create([FromBody] LocationCreateDto dto)
    {
        var result = await _locationService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.ID }, result);
    }

    [Authorize(Policy = "admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<LocationReadDto>> Put([FromRoute] int id, [FromBody] LocationCreateDto dto) =>
        Ok(await _locationService.Update(id, dto));

    [Authorize(Policy = "admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _locationService.Delete(id);
        return NoContent();
    }
}
