using PlatformService.Models;

namespace PlatformService.DTOs;

public record PlatformReadDto(int Id, string Name, string Publisher, string Cost)
{
    public static PlatformReadDto FromModel(Platform platform) =>
        new(platform.Id, platform.Name, platform.Publisher, platform.Cost);
}