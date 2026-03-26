using DDDHibernate.Models.Entities;
public class AccountNHMap : NHSubclassClassMap<Account>
{
    public AccountNHMap()
    {
        Map(x => x.Login);
        Map(x => x.Secret);
    }
}