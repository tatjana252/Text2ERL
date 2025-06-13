using System.Text.Json.Serialization;

namespace ErlDiagram
{
    public enum NodeCategory
    {
        [JsonStringEnumMemberName("entity")]
        Entity,
        [JsonStringEnumMemberName("weak")]
        Weak,
        [JsonStringEnumMemberName("aggregation")]
        Aggregation,
        [JsonStringEnumMemberName("relationship")]
        Relationship,
        [JsonStringEnumMemberName("attribute")]
        Attribute
    }
}
