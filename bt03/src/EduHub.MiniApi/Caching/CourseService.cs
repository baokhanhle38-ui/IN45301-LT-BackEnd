using System.Text.Json;
using EduHub.MiniApi.Data;
using Microsoft.Extensions.Caching.Distributed;

namespace EduHub.MiniApi.Caching;

/// <summary>Result of a cached read: the data plus whether it came from the cache (HIT) or the database (MISS).</summary>
public record CourseListResult(IReadOnlyList<CourseDto> Courses, bool FromCache);

/// <summary>
/// Cache-aside for the course list (slide "Cache danh sách khoá học EduHub").
/// Program.cs registers this class; it receives the repository, the cache and a logger.
/// </summary>
public sealed class CourseService(IEduHubRepository repo, IDistributedCache cache, ILogger<CourseService> logger)
{
    public const string ListKey = "courses:list";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    public async Task<CourseListResult> GetCoursesAsync(CancellationToken ct = default)
    {
        var cacheReadFailed = false;
        try
        {
            var json = await cache.GetStringAsync(ListKey, ct);
            if (!string.IsNullOrEmpty(json))
            {
                var cached = JsonSerializer.Deserialize<IReadOnlyList<CourseDto>>(json);
                if (cached is not null)
                    return new CourseListResult(cached, FromCache: true);
            }
        }
        catch (Exception ex)
        {
            cacheReadFailed = true;
            logger.LogWarning(ex, "Redis read failed for key {Key}; falling back to database.", ListKey);
        }

        var courses = await repo.GetCoursesAsync(ct);

        if (!cacheReadFailed)
        {
            try
            {
                await cache.SetStringAsync(
                    ListKey,
                    JsonSerializer.Serialize(courses),
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = CacheTtl },
                    ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Redis write failed for key {Key}; continuing without caching.", ListKey);
            }
        }

        return new CourseListResult(courses, FromCache: false);
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        try
        {
            await cache.RemoveAsync(ListKey, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Redis remove failed for key {Key}; write succeeded without invalidating cache.", ListKey);
        }
    }
}
