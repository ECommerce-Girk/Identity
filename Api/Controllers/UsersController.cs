using Api.Models.Requests;
using Api.Models.Responses;
using Core.Users;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
public class UserController : ControllerBase
{
    [HttpPost("api/v1/users")]
    [ProducesResponseType(typeof(UserResponse), 201)]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequest request,
        [FromServices] CreateUser cmd,
        CancellationToken ct)
    {
        var cmdInput = new CreateUserModel()
        {
            Email = request.Email,
            Name = request.Name,
            Password = request.Password
        };

        var cmdResult = await cmd.Execute(cmdInput, ct);

        var response = new UserResponse(cmdResult.Id, cmdResult.Email);

        return Created("api/v1/users/" + cmdResult.Id, response);
    }

    [HttpPut("api/v1/users/{id}")]
    [ProducesResponseType(typeof(UserResponse), 200)]
    public async Task<IActionResult> UpdateUser(
        [FromRoute] Guid id,
        [FromBody] UpdateUserRequest request,
        [FromServices] UpdateUser cmd,
        CancellationToken ct)
    {
        var cmdInput = new UpdateUserModel()
        {
            Id = id,
            Email = request.Email,
            Name = request.Name,
            Password = request.Password
        };

        var cmdResult = await cmd.Execute(cmdInput, ct);

        var response = new UserResponse(cmdResult.Id, cmdResult.Email);

        return Ok(response);
    }
}
