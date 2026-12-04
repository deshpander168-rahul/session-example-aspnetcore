using Microsoft.AspNetCore.Http;

public class CustomSession : ISession
{
    private readonly Dictionary<string, byte[]> _data;

    public string Id { get; }

    public bool IsAvailable => true;

    public IEnumerable<string> Keys => _data.Keys;

    public void Set(string key, byte[] value)
    {
        _data[key] = value;
    }

    public bool TryGetValue(string key, out byte[] value)
    {
        return _data.TryGetValue(key, out value);
    }

    public void Remove(string key)
    {
        _data.Remove(key);
    }

    public void Clear()
    {
        _data.Clear();
    }

    public Task LoadAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task CommitAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }


    public CustomSession(string id, Dictionary<string, byte[]> data)
    {
        Id = id;
        _data = data;
    }

}