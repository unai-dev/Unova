using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Unova.API.Controllers.Common;
using Unova.App.Contracts;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;

namespace Unova.API.Controllers;

[Route("api/copies")]
public class CopyController : UnovaController
{
    private readonly ICopyService _copyService;

    public CopyController(ICopyService copyService)
    {
        _copyService = copyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyReadDto>>> Get() =>
        Ok(await _copyService.GetAll());

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<CopyReadDto>> Get([FromRoute] int ID) =>
        Ok(await _copyService.GetByID(ID));

    [HttpGet]
    [Route("detail/{id:int}")]
    public async Task<ActionResult<CopyDetailDto>> GetDetail([FromRoute] int ID) =>
        Ok(await _copyService.GetDetail(ID));

    [Authorize(Policy = "admin")]
    [HttpPost]
    public async Task<ActionResult<CopyReadDto>> Post([FromBody] CopyCreateDto dto)
    {
        var result = await _copyService.Create(dto);

        return CreatedAtAction(
            nameof(Get),
            new { ID = result.ID },
            result
        );
    }

    [Authorize(Policy = "admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CopyReadDto>> Put([FromRoute] int id, [FromBody] CopyUpdateDto dto) =>
        Ok(await _copyService.Update(id, dto));

    [Authorize(Policy = "admin")]
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int ID)
    {
        await _copyService.Delete(ID);
        return NoContent();
    }
}