using DDDHibernate.Models.Entities;
public class RoleNHMap : NHSubclassClassMap<Role>
{
    public RoleNHMap()
    {
        HasMany(x => x.AccountRoles)
            .KeyColumn("role_id")
            .Inverse()
            .Cascade.AllDeleteOrphan();
    }
}