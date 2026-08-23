namespace DDDHibernate.Models.Entities
{
    public class AccountRole : EntityBase
    {
        public virtual Account Account { get; set; }
        public virtual Role Role { get; set; }
    }
}
