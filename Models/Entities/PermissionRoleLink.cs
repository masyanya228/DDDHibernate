namespace DDDHibernate.Models.Entities
{
    public class PermissionRoleLink : EntityBase
    {
        public virtual string Permission { get; set; }
        public virtual Role Role { get; set; }
    }
}