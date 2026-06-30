using System.Collections.Generic;
using Newtonsoft.Json;

namespace Projekt_APP.DTOs
{
    public class NbpResponseDto
    {
        [JsonProperty("rates")]
        public List<NbpRateDto> Rates { get; set; }
    }
}