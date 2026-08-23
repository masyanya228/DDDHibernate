using Quartz;

namespace DDDHibernate.Jobs.Structures
{
    public abstract class JobBase : IJob
    {
        public abstract Task Execute(IJobExecutionContext context);
    }
}
