using TourWebApp.Core.Http;
using Xunit;

namespace TourWebApp.Tests;

public class RouterTests
{
    [Fact]
    public void GetRouteParams_returns_id_for_tours_id_route()
    {
        var router = new Router();
        router.Register("GET", "/tours/{id}", _ => Task.CompletedTask);
        var @params = router.GetRouteParams("GET", "/tours/42");
        Assert.NotNull(@params);
        Assert.Equal("42", @params!["id"]);
    }

    [Fact]
    public void GetRouteParams_returns_null_when_no_match()
    {
        var router = new Router();
        router.Register("GET", "/tours/{id}", _ => Task.CompletedTask);
        Assert.Null(router.GetRouteParams("POST", "/tours/42"));
        Assert.Null(router.GetRouteParams("GET", "/tours"));
        Assert.Null(router.GetRouteParams("GET", "/other"));
    }

    [Fact]
    public void GetRouteParams_matches_root()
    {
        var router = new Router();
        router.Register("GET", "/", _ => Task.CompletedTask);
        var @params = router.GetRouteParams("GET", "/");
        Assert.NotNull(@params);
        Assert.Empty(@params!);
    }
}
