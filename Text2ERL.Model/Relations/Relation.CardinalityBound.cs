using System.Diagnostics;

namespace Text2ERL.Model
{

    public partial class Relation
    {

        public class CardinalityBound
        {
            private string? _value;
            public string? Value
            {
                get => _value;
                
                set
                {
                    if (!IsValid(value))
                        throw new ArgumentException("Invalid cardinality value.");

                    _value = value;
                }
            }

            public CardinalityBound(string value)
            {
                if (!IsValid(value))
                    //throw new ArgumentException("Invalid cardinality value.");
                    Debug.WriteLine($"Invalid cardinality value: {value}");

                Value = value;
            }

            private bool IsValid(string? value)
            {
                if (value == "M" || value == "N") return true;
                if (int.TryParse(value, out int n) && n >= 0) return true;
                return false;
            }

            public override string? ToString() => Value;

            public override bool Equals(object? obj)
            {
                return obj is CardinalityBound bound &&
                       _value == bound._value;
            }
        }

    }
}
