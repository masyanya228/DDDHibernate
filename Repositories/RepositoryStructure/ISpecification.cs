using DDDHibernate.Models.Entities;
using NHibernate.Criterion;
using System.Linq.Expressions;

namespace DDDHibernate.Repositories.RepositoryStructure
{
    public interface ISpecification<T>
    {
        Expression<Func<T, bool>> Criteria { get; }
        List<Expression<Func<T, object>>> Includes { get; }
    }

    public abstract class Specification<T> : ISpecification<T>
    {
        public abstract Expression<Func<T, bool>> Criteria { get; }
        public List<Expression<Func<T, object>>> Includes { get; } = new();

        public Specification<T> And(Specification<T> other)
            => new AndSpecification<T>(this, other);
        public Specification<T> Or(Specification<T> other)
            => new OrSpecification<T>(this, other);
    }

    public class AndSpecification<T> : Specification<T>
    {
        private readonly Specification<T> _left;
        private readonly Specification<T> _right;

        public AndSpecification(Specification<T> left, Specification<T> right)
        {
            _left = left;
            _right = right;
            // Объединяем Includes обоих
            Includes.AddRange(left.Includes);
            Includes.AddRange(right.Includes);
        }

        public override Expression<Func<T, bool>> Criteria
        {
            get
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T));

                var leftBody = System.Linq.Expressions.Expression.Invoke(_left.Criteria, parameter);
                var rightBody = System.Linq.Expressions.Expression.Invoke(_right.Criteria, parameter);

                return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(
                    System.Linq.Expressions.Expression.AndAlso(leftBody, rightBody), parameter);
            }
        }
    }

    public class OrSpecification<T> : Specification<T>
    {
        private readonly Specification<T> _left;
        private readonly Specification<T> _right;

        public OrSpecification(Specification<T> left, Specification<T> right)
        {
            _left = left;
            _right = right;
            Includes.AddRange(left.Includes);
            Includes.AddRange(right.Includes);
        }

        public override Expression<Func<T, bool>> Criteria
        {
            get
            {
                var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T));
                var leftBody = System.Linq.Expressions.Expression.Invoke(_left.Criteria, parameter);
                var rightBody = System.Linq.Expressions.Expression.Invoke(_right.Criteria, parameter);

                return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(
                    System.Linq.Expressions.Expression.OrElse(leftBody, rightBody), parameter);
            }
        }
    }

    public class NotDeletedSpecification<T> : Specification<T> where T : IDeletableEntity
    {
        public override Expression<Func<T, bool>> Criteria
            => entity => !entity.IsDeleted;
    }
}