using POS.Api.Repositories;

namespace POS.Api.Services;

public interface ISettingsService
{
    Task<Dictionary<string, string>> GetAllAsync();
    Task SetAsync(string key, string value);
}

public class SettingsService : ISettingsService
{
    private readonly ISettingsRepository _repo;
    public SettingsService(ISettingsRepository repo) => _repo = repo;

    public async Task<Dictionary<string, string>> GetAllAsync()
    {
        var settings = await _repo.GetAllAsync();
        return settings.ToDictionary(s => s.Key, s => s.Value);
    }

    public Task SetAsync(string key, string value) => _repo.SetAsync(key, value);
}
