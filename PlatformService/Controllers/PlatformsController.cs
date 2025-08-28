using Microsoft.AspNetCore.Mvc;
using PlatformService.Data;
using PlatformService.DTOs;
using PlatformService.Models;

namespace PlatformService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatformsController : ControllerBase
{
    private readonly IPlatformRepository _repository;

    public PlatformsController(IPlatformRepository repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public async Task<IActionResult> GetPlatforms(CancellationToken cancellationToken = default)
    {
        var platforms = await _repository.GetAllPlatformsAsync(cancellationToken);
        List<PlatformReadDto> platformDtos = new();
        foreach (var platform in platforms)
        {
            platformDtos.Add(PlatformReadDto.FromModel(platform));
        }
        return Ok(platformDtos);
    }

    [HttpGet("{id:int}", Name = "GetPlatformById")]
    public async Task<IActionResult> GetPlatformById(int id, CancellationToken cancellationToken = default)
    {
        var platform = await _repository.GetPlatformByIdAsync(id, cancellationToken);
        if (platform == null)
            return NotFound();
        return Ok(PlatformReadDto.FromModel(platform));
    }

    [HttpPost]
    public async Task<IActionResult> CreatePlatform([FromBody] PlatformCreateDto platformDto,
        CancellationToken cancellationToken = default)
    {
        var platform = platformDto.MapToModel();
        _repository.CreatePlatform(platform);
        await _repository.SaveChangesAsync(cancellationToken);
        var createdPlatformDto = PlatformReadDto.FromModel(platform);
        return CreatedAtAction(nameof(GetPlatformById), new { id = createdPlatformDto.Id }, createdPlatformDto);
    }

}