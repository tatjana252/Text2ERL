using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace TEXTER.Domain;
public class Cardinality
{
    [JsonPropertyName("lowerBound")]
    public int LowerBound { get; set; }

    /// <summary>
    /// Use -1 to represent "many".
    /// </summary>
    [JsonPropertyName("upperBound")]
    public int UpperBound { get; set; }
}
