using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fluxer.API
{
    internal class GuildScheduledEventEntityMetadata
    {
        [JsonProperty("location")]
        public Optional<string> Location { get; set; }
    }
}
