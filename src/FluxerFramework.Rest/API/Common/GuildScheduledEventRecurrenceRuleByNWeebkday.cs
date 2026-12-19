using Newtonsoft.Json;

namespace FluxerFramework.API;

public class GuildScheduledEventRecurrenceRuleByNWeekday
{
    [JsonProperty("n")]
    public int WeekNumber { get; set; }

    [JsonProperty("day")]
    public RecurrenceRuleWeekday Day { get; set; }
}
