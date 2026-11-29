using System;

public abstract class SubscribableVariableBase<T>
{
    protected T value;

    public T Value { get => default; }

    public event Action<T> OnChange;

    protected SubscribableVariableBase(T value) { }

    public override bool Equals(object obj) { return default; }
    public override int GetHashCode() { return default; }
    public static implicit operator T(SubscribableVariableBase<T> s) { return default; }
    public bool Equals(SubscribableVariableBase<T> other) { return default; }
    public static bool operator ==(SubscribableVariableBase<T> a, SubscribableVariableBase<T> b) { return default; }
    public static bool operator !=(SubscribableVariableBase<T> a, SubscribableVariableBase<T> b) { return default; }
    public static bool operator !=(SubscribableVariableBase<T> a, T b) { return default; }
    public static bool operator ==(SubscribableVariableBase<T> a, T b) { return default; }
    public static bool operator !=(T b, SubscribableVariableBase<T> a) { return default; }
    public static bool operator ==(T b, SubscribableVariableBase<T> a) { return default; }
    protected void Notify() { }
}
