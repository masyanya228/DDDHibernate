using DDDHibernate.Jobs.Structures;
using DDDHibernate.Xtensions;
using Quartz;
using System.Reflection;

namespace DDDHibernate.DI
{
    public class JonRegistrator
    {
        private readonly ISchedulerFactory schedulerFactory;
        public JonRegistrator()
        {
            this.schedulerFactory = Container._serviceProvider.GetRequiredService<ISchedulerFactory>();
        }

        public async Task<int> RegisterAllJobs()
        {
            var result = 0;
            var mappings = typeof(JobCronBase).GetImplementations();
            foreach (var item in mappings)
            {
                try
                {
                    await RegisterJobWithCron(item);
                    result++;
                }
                catch(Exception ex)
                {
                    //todo - log
                }
            }
            return result;
        }

        public async Task<DateTimeOffset> RegisterJobWithCron(JobCronBase job)
        {
            var jobDetail = JobBuilder.Create(job.GetType())
                .Build();

            var trigger = TriggerBuilder.Create()
                .WithCronSchedule(job.CroneTime)
                .Build();

            var scheduler = await schedulerFactory.GetScheduler();
            return await scheduler.ScheduleJob(jobDetail, trigger);
        }

        public async Task<DateTimeOffset> RegisterJobWithCron(Type jobType)
        {
            var jobDetail = JobBuilder.Create(jobType)
                .Build();

            var instance = Activator.CreateInstance(jobType);

            PropertyInfo? propertyInfo = jobType.GetProperty("CroneTime");
            object? v = propertyInfo.GetValue(instance);
            var trigger = TriggerBuilder.Create()
                .WithCronSchedule(v.ToString())
                .Build();

            var scheduler = await schedulerFactory.GetScheduler();
            return await scheduler.ScheduleJob(jobDetail, trigger);
        }
    }
}
