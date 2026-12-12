namespace Engine;

public class ObservedProperty<T>
{
    public delegate void ValueChangedDelegate(T oldValue, T newValue);
    public event ValueChangedDelegate? Changed;

    private readonly ObservedProperty<bool>? _lockProperty;

    public ObservedProperty(T initial, ObservedProperty<bool>? lockProperty = null)
    {
        Value = initial;
        _lockProperty = lockProperty;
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

    public bool Locked => field || (_lockProperty?.Value ?? false);

    public IDisposable KeepUpdated(Action<T> func)
    {
        func.Invoke(Value);
        Changed += Handle;
        return new UnsubscribeOnDispose(this, Handle);

        void Handle(T _, T newValue)
        {
            func.Invoke(newValue);
        }
    }

    public static implicit operator T(ObservedProperty<T> obs) => obs.Value;

    public override string ToString()
    {
        return $"{nameof(ObservedProperty<>)} {{ {nameof(Value)} = {Value} }}";
    }

    private sealed class UnsubscribeOnDispose(ObservedProperty<T> obs, ValueChangedDelegate func) : IDisposable
    {
        public void Dispose()
        {
            obs.Changed -= func;
        }
    }
}