namespace Engine;

public class ObservedProperty<T>(T initial)
{
    public delegate void ValueChangedDelegate(T oldValue, T newValue);

    public event ValueChangedDelegate? Changed;

    public T Value
    {
        get;
        set
        {
            if (Equals(field, value)) return;
            var old = field;
            field = value;
            Changed?.Invoke(old, field);
        }
    } = initial;

    public static implicit operator T(ObservedProperty<T> obs) => obs.Value;

    public override string ToString()
    {
        return $"{nameof(ObservedProperty<>)} {{ {nameof(Value)} = {Value} }}";
    }
}