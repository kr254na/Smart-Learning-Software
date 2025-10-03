using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Teaching_Software
{
    public class MurfResponse
    {
        [JsonPropertyName("audioFile")]
        public string AudioFile { get; set; }

        [JsonPropertyName("audioLengthInSeconds")]
        public double AudioLengthInSeconds { get; set; }

        // Murf returns other fields, but AudioFile is the most critical
    }
}
