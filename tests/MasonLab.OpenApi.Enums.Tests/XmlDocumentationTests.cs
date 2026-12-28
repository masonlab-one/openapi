using System.Xml.Linq;

namespace MasonLab.OpenApi.Enums.Tests;

public sealed class XmlDocumentationTests
{
    [Fact]
    public void Plain_text_collapses_whitespace_and_names_references()
    {
        var summary = XElement.Parse(
            "<summary>\n  Sent <c>daily</c> to the\n  <see cref=\"T:App.Owner\"/>, see <paramref name=\"when\"/>.\n</summary>");

        Assert.Equal("Sent daily to the Owner, see when.", XmlDocumentation.PlainText(summary));
    }

    [Fact]
    public void Parse_keeps_only_field_summaries()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");
        File.WriteAllText(path, """
            <?xml version="1.0"?>
            <doc><members>
              <member name="T:App.Status"><summary>The type.</summary></member>
              <member name="F:App.Status.Open"><summary>Still open.</summary></member>
              <member name="F:App.Status.Closed"><remarks>No summary.</remarks></member>
            </members></doc>
            """);
        try
        {
            var summaries = XmlDocumentation.Parse(path);

            Assert.Equal("Still open.", Assert.Single(summaries).Value);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void A_broken_file_gives_no_summaries()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");
        File.WriteAllText(path, "<doc><members>");
        try
        {
            Assert.Empty(XmlDocumentation.Parse(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("/app/Api.dll", "Api", "/app/", "/app/Api.xml")]
    [InlineData("", "Api", "/app/", "/app/Api.xml")]
    [InlineData(null, "Api", null, null)]
    [InlineData("", null, "/app/", null)]
    public void The_file_is_beside_the_assembly_or_in_the_base_directory_of_a_bundle(
        string? location, string? name, string? baseDirectory, string? expected)
    {
        Assert.Equal(expected, XmlDocumentation.PathOf(location, name, baseDirectory));
    }
}
