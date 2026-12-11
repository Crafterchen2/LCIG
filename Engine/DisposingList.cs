namespace Engine;

public sealed class DisposingList : DisposingList<IDisposable>
{
    public DisposingList() { }
    public DisposingList(IEnumerable<IDisposable> collection) : base(collection) { }
    public DisposingList(int capacity) : base(capacity) { }
}

public class DisposingList<T> : List<T>, IDisposable where T : IDisposable
{
    public DisposingList() { }
    public DisposingList(IEnumerable<T> collection) : base(collection) { }
    public DisposingList(int capacity) : base(capacity) { }

    public void Dispose()
    {
        foreach (var toDispose in this) toDispose.Dispose();
    }
}