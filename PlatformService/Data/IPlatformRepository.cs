using PlatformService.Models;

namespace PlatformService.Data;

public interface IPlatformRepository
{
    
    public bool SaveChanges();
    public Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
    public IEnumerable<Platform> GetAllPlatforms();
    public Task<IEnumerable<Platform>> GetAllPlatformsAsync(CancellationToken cancellationToken = default);
    public Platform? GetPlatformById(int id);
    public Task<Platform?> GetPlatformByIdAsync(int id, CancellationToken cancellationToken = default);
    public void CreatePlatform(Platform platform);
}