using System.Linq.Expressions;

namespace DDDHibernate.Repositories.RepositoryStructure
{
    public class InterceptableQueryProvider<T> : IQueryProvider
    {
        private readonly IQueryProvider _inner;
        private readonly Action<IList<T>> _onAfter;

        public InterceptableQueryProvider(IQueryProvider inner, Action<IList<T>> onAfter)
        {
            _inner = inner;
            _onAfter = onAfter;
        }

        public IQueryable CreateQuery(Expression expression)
            => new InterceptableQueryable<T>(
                (IQueryable<T>)_inner.CreateQuery<T>(expression),
                onAfter: _onAfter);

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            var inner = _inner.CreateQuery<TElement>(expression);

            if (inner is IQueryable<T> typedQuery)
                return (IQueryable<TElement>)new InterceptableQueryable<T>(
                    typedQuery, onAfter: _onAfter);

            return inner;
        }

        public object Execute(Expression expression)
            => _inner.Execute(expression);

        public TResult Execute<TResult>(Expression expression)
        {
            var result = _inner.Execute<TResult>(expression);

            if (result is IList<T> list)
                _onAfter?.Invoke(list);
            else if (result is IEnumerable<T> enumerable)
                _onAfter?.Invoke(enumerable.ToList());

            return result;
        }
    }
}
