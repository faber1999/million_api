using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<PropertyDto>>> GetProperties([FromQuery] PropertyFilterDto filter)
    {
        try
        {
            var properties = await _propertyService.GetPropertiesAsync(filter);
            return Ok(properties);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyDto>> GetProperty(string id)
    {
        try
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            return property == null ? NotFound() : Ok(property);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<PropertyDto>> CreateProperty([FromBody] CreatePropertyDto createDto)
    {
        try
        {
            var property = await _propertyService.CreatePropertyAsync(createDto);
            return CreatedAtAction(nameof(GetProperty), new { id = property.Id }, property);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<PropertyDto>> UpdateProperty(string id, [FromBody] UpdatePropertyDto updateDto)
    {
        try
        {
            var property = await _propertyService.UpdatePropertyAsync(id, updateDto);
            return property == null ? NotFound() : Ok(property);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteProperty(string id)
    {
        try
        {
            var deleted = await _propertyService.DeletePropertyAsync(id);
            return deleted ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}