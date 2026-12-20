using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Unova.API.Controllers.Common;
using Unova.App.Contracts;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;

namespace Unova.API.Controllers;

[Route("api/languages")]
public class LanguageController : UnovaController
{
    private readonly ILanguageService _languageService;

    public LanguageController(ILanguageService languageService)
    {
        _languageService = languageService;
    }

    //Publico: el formulario de registro necesita los idiomas
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LanguageReadDto>>> GetAll() =>
        Ok(await _languageService.GetAll());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LanguageReadDto>> GetById(int id) =>
        Ok(await _languageService.GetByID(id));

    //El detalle incluye datos de los usuarios
    [Authorize(Policy = "admin")]
    [HttpGet("detail/{id:int}")]
    public async Task<ActionResult<LanguageDetailDto>> GetDetail(int id) =>
        Ok(await _languageService.GetDetail(id));

    [Authorize(Policy = "admin")]
    [HttpPost]
    public async Task<ActionResult<LanguageReadDto>> Create([FromBody] LanguageCreateDto dto)
    {
        var result = await _languageService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.ID }, result);
    }

    [Authorize(Policy = "admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<LanguageReadDto>> Put([FromRoute] int id, [FromBody] LanguageCreateDto dto) =>
        Ok(await _languageService.Update(id, dto));

    [Authorize(Policy = "admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _languageService.Delete(id);
        return NoContent();
    }
}
