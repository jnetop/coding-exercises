namespace UserTracking.Behavior.Abstractions.Repositories
{
    public interface IRepository<T>
    {
        void Add(T value);
        IEnumerable<T> List();
    }
}
