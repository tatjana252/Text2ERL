using Text2ERL.Model.Entities;

namespace Text2ERL.Model
{

    public partial class Relation
    {
        public class Mapping
        {
            public Entity? DomainEntity { get; set; }
            public Entity? CoDomainEntity { get; set; }
            public CardinalityBound? UpperBound { get; set; }
            public CardinalityBound? LowerBound { get; set; }
            public string? RoleName { get; set; }

            public override bool Equals(object? obj)
            {
                return obj is Mapping mapping &&
                       EqualityComparer<Entity>.Default.Equals(DomainEntity, mapping.DomainEntity) &&
                       EqualityComparer<Entity>.Default.Equals(CoDomainEntity, mapping.CoDomainEntity) &&
                       EqualityComparer<CardinalityBound>.Default.Equals(UpperBound, mapping.UpperBound) &&
                       EqualityComparer<CardinalityBound>.Default.Equals(LowerBound, mapping.LowerBound) &&
                       RoleName == mapping.RoleName;
            }

            public static bool operator ==(Mapping? left, Mapping? right)
            {
                return EqualityComparer<Mapping>.Default.Equals(left, right);
            }

            public static bool operator !=(Mapping? left, Mapping? right)
            {
                return !(left == right);
            }
        }

    }
}
