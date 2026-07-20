using DotnetApiLearn.Models;

namespace DotnetApiLearn.Services;

/// <summary>
/// In-memory store (giống biến array/Map trong Node, mất khi restart).
/// Singleton → 1 instance cho cả app (giống module-level variable trong Express).
/// </summary>
public class TodoStore
{
    private readonly List<Todo> _todos = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<Todo> GetAll()
    {
        lock (_lock)
        {
            return _todos.ToList();
        }
    }

    public Todo? GetById(int id)
    {
        lock (_lock)
        {
            return _todos.FirstOrDefault(t => t.Id == id);
        }
    }

    public Todo Add(string title)
    {
        lock (_lock)
        {
            var todo = new Todo
            {
                Id = _nextId++,
                Title = title,
                IsDone = false
            };
            _todos.Add(todo);
            return todo;
        }
    }

    public Todo? Update(int id, string title, bool isDone)
    {
        lock (_lock)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return null;

            todo.Title = title;
            todo.IsDone = isDone;
            return todo;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return false;
            _todos.Remove(todo);
            return true;
        }
    }
}
