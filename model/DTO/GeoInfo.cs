using Newtonsoft.Json;

namespace blockedcountry.model.DTO
{
    public class GeoInfo
    {
        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("country")]
        public string CountryName { get; set; }
    }
}
