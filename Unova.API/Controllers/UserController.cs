using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Unova.API.Controllers.Common;
using Unova.App.Contracts;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;

namespace Unova.API.Controllers;

[Route("api/users")]
public class UserController : UnovaController
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [Authorize(Policy = "admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserReadDto>>> Get() =>
        Ok(await _userService.GetAll());

    [HttpGet]
    [Route("me")]
    public async Task<ActionResult<UserReadDto>> GetMe() =>
        Ok(await _userService.GetMe());

    [Authorize(Policy = "admin")]
    [HttpGet]
    [Route("{ID}")]
    public async Task<ActionResult<UserReadDto>> Get([FromRoute] int ID) =>
        Ok(await _userService.GetByID(ID));

    [Authorize(Policy = "admin")]
    [HttpGet]
    [Route("detail/{ID}")]
    public async Task<ActionResult<UserDetailDto>> GetDetail([FromRoute] int ID) =>
        Ok(await _userService.GetDetail(ID));

    [Authorize(Policy = "admin")]
    [HttpPost]
    public async Task<ActionResult<UserReadDto>> Post([FromBody] UserCreateDto dto)
    {
        var result = await _userService.Create(dto);
        return CreatedAtAction(nameof(Get), new { ID = result.ID }, result);
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserReadDto>> PutMe([FromBody] ProfileUpdateDto dto) =>
        Ok(await _userService.UpdateMe(dto));

    [Authorize(Policy = "admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserReadDto>> Put([FromRoute] int id, [FromBody] UserUpdateDto dto) =>
        Ok(await _userService.Update(id, dto));

    [Authorize(Policy = "admin")]
    [HttpDelete]
    [Route("{ID}")]
    public async Task<ActionResult> Delete([FromRoute] int ID)
    {
        await _userService.Delete(ID);
        return NoContent();
    }

    [Authorize(Policy = "admin")]
    [HttpPost]
    [Route("reactivate/{ID}")]
    public async Task<IActionResult> Reactivate([FromRoute] int ID)
    {
        await _userService.Reactivate(ID);
        return NoContent();
    }
}
