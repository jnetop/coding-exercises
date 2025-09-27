using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using UserTracking.Behavior.Abstractions.Repositories;
using UserTracking.Behavior.Models;

namespace UserTracking.Infra.Repositories.InMemory
{
    public class InMemoryRepository(ILogger<InMemoryRepository> _logger) : IRepository<UserActivity>
    {
        private static readonly ConcurrentBag<UserActivity> _store = new();

        public void Add(UserActivity value)
        {
            _store.Add(value);
        }

        public IEnumerable<UserActivity> List() => [.. _store];
    }
}
