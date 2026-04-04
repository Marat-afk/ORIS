using TourWebApp.Core.Templating;
using Xunit;

namespace TourWebApp.Tests;

public class TemplateEngineTests
{
    [Fact]
    public void Render_substitutes_variable()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "Hello {{Name}}!");
            var result = TemplateEngine.Render(path, new { Name = "World" });
            Assert.Equal("Hello World!", result);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void Render_handles_missing_property_as_empty()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "A{{Missing}}B");
            var result = TemplateEngine.Render(path, new { });
            Assert.Equal("AB", result);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void Render_for_loop_iterates_collection()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "{{for item in Items}}{{Value}}{{end}}");
            var model = new { Items = new[] { new { Value = "a" }, new { Value = "b" } } };
            var result = TemplateEngine.Render(path, model);
            Assert.Equal("ab", result);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void Render_if_true_renders_block()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "{{if Show}}yes{{end}}");
            var result = TemplateEngine.Render(path, new { Show = true });
            Assert.Equal("yes", result);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void Render_if_false_skips_block()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "{{if Show}}yes{{end}}");
            var result = TemplateEngine.Render(path, new { Show = false });
            Assert.Equal("", result);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
