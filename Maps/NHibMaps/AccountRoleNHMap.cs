using DDDHibernate.Models.Entities;
public class AccountRoleNHMap : NHSubclassClassMap<AccountRole>
{
    public AccountRoleNHMap()
    {
        References(x => x.Account).Column("account_id").Not.Nullable();
        References(x => x.Role).Column("role_id").Not.Nullable();
    }
}