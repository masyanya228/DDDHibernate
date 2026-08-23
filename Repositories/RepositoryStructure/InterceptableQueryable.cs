using System.Collections;
using System.Linq.Expressions;

namespace DDDHibernate.Repositories.RepositoryStructure
{
    public class InterceptableQueryable<T> : IQueryable<T>, IOrderedQueryable<T>
    {
        private readonly IQueryable<T> _inner;
        private readonly Action<IQueryable<T>> _onBefore;
        private readonly Action<IList<T>> _onAfter;

        // Provider теперь кастомный — перехватывает любые LINQ операции
        public IQueryProvider Provider { get; }
        public Type ElementType => _inner.ElementType;
        public Expression Expression => _inner.Expression;

        public InterceptableQueryable(
            IQueryable<T> inner,
            Action<IQueryable<T>> onBefore = null,
            Action<IList<T>> onAfter = null)
        {
            _inner = inner;
            _onBefore = onBefore;
            _onAfter = onAfter;
            Provider = new InterceptableQueryProvider<T>(inner.Provider, onAfter);
        }

        public IEnumerator<T> GetEnumerator()
        {
            _onBefore?.Invoke(this);
            var list = _inner.ToList();
            _onAfter?.Invoke(list);
            return list.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
