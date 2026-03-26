using DDDHibernate.Models.Entities;

public class NamedEntityMap : NHSubclassClassMap<NamedEntity>
{
    public NamedEntityMap()
    {
        Abstract();
        Map(x => x.Name);
    }
}