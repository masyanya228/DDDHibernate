using System.Runtime.CompilerServices;

namespace DDDHibernate.Models.Entities
{
    public abstract class EntityBase : IEquatable<EntityBase>, IEntityBase
    {
        public virtual Guid Id { get; set; }

        public virtual DateTime TimeStamp { get; set; } = DateTime.Now;

        public virtual bool Equals(EntityBase other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true; // один и тот же объект
            if (other.GetType() != GetType()) return false;
            if (Id == Guid.Empty || other.Id == Guid.Empty) return false; // новые сущности не равны
            return Id == other.Id;
        }

        public override bool Equals(object obj) => obj is EntityBase invest && Equals(invest);

        public override int GetHashCode() =>
            Id == Guid.Empty ? RuntimeHelpers.GetHashCode(this) : Id.GetHashCode();

        public static bool operator ==(EntityBase a, EntityBase b) => a?.Equals(b) ?? (a is null && b is null);

        public static bool operator !=(EntityBase a, EntityBase b) => !(a == b);
    }
}