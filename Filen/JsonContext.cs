using System.Text.Json.Serialization;

namespace Filen;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = false)]
[JsonSerializable(typeof(SessionData))]
public partial class JsonContext : JsonSerializerContext {

}