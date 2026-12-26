using EduHub.MiniApi.Tests.Support;

namespace EduHub.MiniApi.Tests.Integration;

/// <summary>3.2: integration tests through HTTP with ApiFactory (no real PostgreSQL or Redis).</summary>
public class ApiTests
{
    // TODO(bt03-3.2): write tests that create their own ApiFactory (await using var factory = new ApiFactory();)
    //   and an HttpClient (factory.CreateClient()), then check:
    //   1. GET /api/v1/courses twice: the first response has X-Cache: MISS, the second X-Cache: HIT,
    //      and factory.Repository.CoursesQueryCount == 1
    //   2. after a successful POST, the next GET is a MISS again
    //   3. preflight OPTIONS from http://localhost:5173 returns Access-Control-Allow-Origin;
    //      from another origin the header is missing
    //   4. too many POST requests -> 429 with Content-Type application/problem+json
    [Fact]
    public void TODO_Viet_Integration_Test()
    {
        _ = typeof(ApiFactory);
        Assert.Fail("TODO(bt03-3.2): replace this placeholder with real integration tests.");
    }
}
