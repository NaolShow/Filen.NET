using System.Text.Json.Serialization;

namespace Filen.API {

    /// <summary>
    /// Represents sent data to the <see cref="FilenAPI.UserMasterKeysRoute"/>
    /// </summary>
    public struct UserMasterKeysRequest {

        [JsonPropertyName("masterKeys")] public string MasterKeys { get; set; }

        public UserMasterKeysRequest(string masterKeys) => MasterKeys = masterKeys;

    }

}
