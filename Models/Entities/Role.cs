namespace DDDHibernate.Models.Entities
{
    public class Role : NamedEntity
    {
        public virtual IList<AccountRole> AccountRoles { get; set; } = new List<AccountRole>();
        public virtual IEnumerable<Account> Accounts => AccountRoles.Select(x => x.Account);
    }
}