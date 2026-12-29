using System.Text.Json.Nodes;

namespace DesignPatterns.Composite;

public static class InDotNet
{
    public static string Run()
    {
        JsonNode course = new JsonObject
        {
            ["minutes"] = new JsonArray(5, 10),
            ["title"] = JsonValue.Create("CSharp")
        };
        return course.ToJsonString();
    }
}
