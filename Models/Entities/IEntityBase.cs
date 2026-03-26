namespace DDDHibernate.Models.Entities
{
    public interface IEntityBase
    {
        Guid Id { get; set; }
        DateTime TimeStamp { get; set; }
    }
}