namespace DDDHibernate.Models.Entities
{
    public interface IAuditableEntity : IEntityBase
    {
        DateTime? UpdatedAt { get; set; }
        Account CreatedBy { get; set; }
        Account UpdatedBy { get; set; }
    }
}
