namespace DDDHibernate.Models.Entities
{
    public interface IDeletableEntity
    {
        public abstract DateTime DeletedStamp { get; set; }

        public abstract bool IsDeleted { get; set; }
    }
}
