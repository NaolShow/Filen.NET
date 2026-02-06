using System.Text.Json.Serialization;

namespace Filen.API;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = false)]

[JsonSerializable(typeof(AuthInfoRequest))]
[JsonSerializable(typeof(AuthInfoResponse))]

[JsonSerializable(typeof(LoginResponse))]
[JsonSerializable(typeof(LoginRequest))]

[JsonSerializable(typeof(DirColorRequest))]
[JsonSerializable(typeof(DirColorResponse))]
[JsonSerializable(typeof(DirContentRequest))]
[JsonSerializable(typeof(DirContentResponse))]
[JsonSerializable(typeof(DirCreateRequest))]
[JsonSerializable(typeof(DirCreateResponse))]
[JsonSerializable(typeof(DirPresentRequest))]
[JsonSerializable(typeof(DirPresentResponse))]
[JsonSerializable(typeof(DirRenameRequest))]
[JsonSerializable(typeof(DirRenameResponse))]
[JsonSerializable(typeof(DirTrashRequest))]
[JsonSerializable(typeof(DirTrashResponse))]

[JsonSerializable(typeof(FileVersionsRequest))]
[JsonSerializable(typeof(FileVersionsResponse))]

[JsonSerializable(typeof(UserInfoResponse))]
[JsonSerializable(typeof(UserMasterKeysRequest))]
[JsonSerializable(typeof(UserMasterKeysResponse))]

[JsonSerializable(typeof(FolderMetadata))]
public partial class JsonContext : JsonSerializerContext {

}