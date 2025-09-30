using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerService _ownerService;

    public OwnersController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<OwnerDto>>> GetOwners()
    {
        try
        {
            var owners = await _ownerService.GetOwnersAsync();
            return Ok(owners);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<OwnerDto>> GetOwner(string id)
    {
        try
        {
            var owner = await _ownerService.GetOwnerByIdAsync(id);
            return owner == null ? NotFound() : Ok(owner);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<OwnerDto>> CreateOwner([FromBody] CreateOwnerDto createDto)
    {
        try
        {
            var owner = await _ownerService.CreateOwnerAsync(createDto);
            return CreatedAtAction(nameof(GetOwner), new { id = owner.Id }, owner);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<OwnerDto>> UpdateOwner(string id, [FromBody] UpdateOwnerDto updateDto)
    {
        try
        {
            var owner = await _ownerService.UpdateOwnerAsync(id, updateDto);
            return owner == null ? NotFound() : Ok(owner);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteOwner(string id)
    {
        try
        {
            var result = await _ownerService.DeleteOwnerAsync(id);
            
            if (result.IsFailure)
            {
                // Si el owner tiene propiedades asociadas, retornar 409 Conflict
                if (result.Error.Code == "Owner.HasAssociatedProperties")
                {
                    return Conflict(result.Error);
                }
                
                // Si el owner no existe, retornar 404 Not Found
                if (result.Error.Code == "Owner.NotFound")
                {
                    return NotFound(result.Error);
                }
                
                // Para otros errores, retornar 400 Bad Request
                return BadRequest(result.Error);
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}