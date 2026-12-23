using System.Data.Common;
using System.Text;

namespace DesignPatterns.Tests.Builder;

/// <summary>Builder có sẵn trong .NET.</summary>
public class DotNetBuilderTests
{
    [Fact]
    public void StringBuilder_AppendSteps_BuildsImmutableString() =>
        Assert.Equal("Xin chào, An!", new StringBuilder().Append("Xin chào").Append(", ").Append("An").Append('!').ToString());

    [Fact]
    public void UriBuilder_SetParts_BuildsUri()
    {
        var builder = new UriBuilder { Scheme = "https", Host = "example.com", Port = 8443, Path = "orders", Query = "page=2" };
        Assert.Equal("https://example.com:8443/orders?page=2", builder.Uri.AbsoluteUri);
    }

    [Fact]
    public void DbConnectionStringBuilder_SpecialCharacters_AreQuoted()
    {
        // Tự nối chuỗi sẽ hỏng vì mật khẩu có dấu ';'.
        var builder = new DbConnectionStringBuilder { ["Server"] = "db", ["Password"] = "a;b" };
        Assert.Equal("Server=db;Password=\"a;b\"", builder.ConnectionString);
    }
}
