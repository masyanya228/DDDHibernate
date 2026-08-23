using DDDHibernate.Models.Entities;
public class AccountNHMap : NHSubclassClassMap<Account>
{
    public AccountNHMap()
    {
        Map(x => x.Login);
        Map(x => x.Secret);
        Map(x => x.DeletedStamp);
        Map(x => x.IsDeleted);
        Map(x => x.UpdatedAt);
        References(x => x.CreatedBy);
        References(x => x.UpdatedBy);
        HasMany(x => x.AccountRoles)
            .KeyColumn("account_id")
            .Inverse()
            .Cascade.AllDeleteOrphan();
    }
}