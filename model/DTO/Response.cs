using Newtonsoft.Json;
using System.Security.Cryptography.Xml;

namespace blockedcountry.model.DTO
{
    public class Response
    {
        [JsonProperty("geo")]
        public GeoInfo Geo { get; set; }
    }
}
