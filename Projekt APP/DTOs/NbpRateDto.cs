using Newtonsoft.Json;

namespace Projekt_APP.DTOs
{
    public class NbpRateDto
    {
        [JsonProperty("effectiveDate")]
        public string EffectiveDate { get; set; }

        [JsonProperty("mid")]
        public decimal Mid { get; set; }
    }
}