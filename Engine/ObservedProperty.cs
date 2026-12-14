namespace Engine;

public interface IObservedProperty<T>
{
    delegate void ValueDeltaDelegate(T oldValue, T newValue);

    T Value { get; set; }
    bool Locked { get; }
    
    IDisposable KeepUpdated(Action<T> func);
    IDisposable LockedKeepUpdated(Action<bool> func);
    void AddSubscriber(ValueDeltaDelegate subscriber);
    void RemoveSubscriber(ValueDeltaDelegate subscriber);

    sealed class UnsubscribeOnDispose(IObservedProperty<T> obs, ValueDeltaDelegate func) : IDisposable
    {
        public void Dispose() => obs.RemoveSubscriber(func);
    }

    sealed class DummyDisposable : IDisposable { public void Dispose() { } }
}

public class ObservedProperty<T> : IObservedProperty<T>
{
    public event IObservedProperty<T>.ValueDeltaDelegate? Changed;
    public void AddSubscriber(IObservedProperty<T>.ValueDeltaDelegate subscriber) => Changed += subscriber;
    public void RemoveSubscriber(IObservedProperty<T>.ValueDeltaDelegate subscriber) => Changed -= subscriber;

    private readonly IObservedProperty<bool>? _lock;

    public ObservedProperty(T initial, IObservedProperty<bool>? lockProperty = null)
    {
        Value = initial;
        _lock = lockProperty;
    }

    public ObservedProperty(T initial, bool alwaysLocked)
    {
        Value = initial;
        Locked = alwaysLocked;
    }

    public T Value
    {
        get;
        set
        {
            if (Locked || Equals(field, value)) return;
            var old = field;
            field = value;
            Changed?.Invoke(old, field);
        }
    }

    // field == true && _lock is not null can never happen by design.
    public bool Locked => field || (_lock?.Value ?? false);

    public IDisposable KeepUpdated(Action<T> func)
    {
        func.Invoke(Value);
        Changed += Handle;
        return new IObservedProperty<T>.UnsubscribeOnDispose(this, Handle);

        void Handle(T _, T newValue)
        {
            func.Invoke(newValue);
        }
    }

    public IDisposable LockedKeepUpdated(Action<bool> func) => _lock?.KeepUpdated(func) ?? new IObservedProperty<T>.DummyDisposable();

    public override string ToString()
    {
        return $"{nameof(ObservedProperty<>)} {{ {nameof(Value)} = {Value} }}";
    }
}

public class ObservedPropertyPassthrough<T>(IObservedProperty<T> src) : IObservedProperty<T>
{
    public virtual T Value
    {
        get => src.Value;
        set => src.Value = value;
    }

    public bool Locked => src.Locked;

    public void AddSubscriber(IObservedProperty<T>.ValueDeltaDelegate subscriber) => src.AddSubscriber(subscriber);
    public void RemoveSubscriber(IObservedProperty<T>.ValueDeltaDelegate subscriber) => src.RemoveSubscriber(subscriber);
    public IDisposable KeepUpdated(Action<T> func) => src.KeepUpdated(func);
    public IDisposable LockedKeepUpdated(Action<bool> func) => src.LockedKeepUpdated(func);
}

public class ObservedBoolProperty : ObservedProperty<bool>
{
    public ObservedBoolProperty(bool initial, IObservedProperty<bool>? lockProperty = null) : base(initial, lockProperty) { }
    public ObservedBoolProperty(bool initial, bool alwaysLocked) : base(initial, alwaysLocked) { }

    public IObservedProperty<bool> CreateInverted() => new Inverted(this);

    private sealed class Inverted(ObservedBoolProperty src) : ObservedPropertyPassthrough<bool>(src)
    {
        public override bool Value
        {
            get => !src.Value;
            set => src.Value = !value;
        }
    }
}