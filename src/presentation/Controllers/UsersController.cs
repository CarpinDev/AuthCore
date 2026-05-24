using AuthCore.Application.Abstractions.Responses;
using AuthCore.Application.Abstractions.Services;
using AuthCore.Application.Dtos;
using AuthCore.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace AuthCore.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<GetUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IResponse>> GetById(string id, CancellationToken cancellationToken)
    {
        var traceId = HttpContext.TraceIdentifier;

        if (string.IsNullOrEmpty(id))
        {
            return BadRequest(ApiResponse<object>.Fail(
                string.Format(Shared.Constants.ApiMessage._400_EmptyField, "id"), 
                traceId));
        }

        var result = await userService.GetByIdAsync(id, cancellationToken);
        if (result is null)
        {
            return NotFound(ApiResponse<object>.Fail(
                Shared.Constants.ApiMessage._400_ResourceNotFound, 
                traceId));
        }

        return Ok(ApiResponse<GetUserDto>.Ok(
            result, 
            Shared.Constants.ApiMessage._200_OperationCompletedSuccessfully, 
            traceId));
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetUserDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IResponse>> GetAll(CancellationToken cancellationToken)
    {
        var traceId = HttpContext.TraceIdentifier;

        var result = await userService.GetAllAsync(cancellationToken);

        return Ok(ApiResponse<IEnumerable<GetUserDto>>.Ok(
            result, 
            Shared.Constants.ApiMessage._200_OperationCompletedSuccessfully, 
            traceId));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<GetUserDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IResponse>> Create([FromBody] CreateUserDto dto, CancellationToken cancellationToken)
    {
        var traceId = HttpContext.TraceIdentifier;

        if (string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email))
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Username and Email are required", 
                traceId));
        }

        var result = await userService.CreateAsync(dto, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, 
            ApiResponse<GetUserDto>.Ok(
                result, 
                "User created successfully", 
                traceId));
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<GetUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IResponse>> Update(string id, [FromBody] UpdateUserDto dto, CancellationToken cancellationToken)
    {
        var traceId = HttpContext.TraceIdentifier;

        if (string.IsNullOrEmpty(id))
        {
            return BadRequest(ApiResponse<object>.Fail(
                string.Format(Shared.Constants.ApiMessage._400_EmptyField, "id"), 
                traceId));
        }

        var updateDto = new UpdateUserDto(id, dto.Username, dto.Email, dto.UpdatedBy);
        var result = await userService.UpdateAsync(updateDto, cancellationToken);

        if (result is null)
        {
            return NotFound(ApiResponse<object>.Fail(
                Shared.Constants.ApiMessage._400_ResourceNotFound, 
                traceId));
        }

        return Ok(ApiResponse<GetUserDto>.Ok(
            result, 
            "User updated successfully", 
            traceId));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IResponse>> Delete(string id, CancellationToken cancellationToken)
    {
        var traceId = HttpContext.TraceIdentifier;

        if (string.IsNullOrEmpty(id))
        {
            return BadRequest(ApiResponse<object>.Fail(
                string.Format(Shared.Constants.ApiMessage._400_EmptyField, "id"), 
                traceId));
        }

        var result = await userService.DeleteAsync(id, cancellationToken);

        if (!result)
        {
            return NotFound(ApiResponse<object>.Fail(
                Shared.Constants.ApiMessage._400_ResourceNotFound, 
                traceId));
        }

        return Ok(ApiResponse<object>.Ok(
            new { }, 
            "User deleted successfully", 
            traceId));
    }
}
