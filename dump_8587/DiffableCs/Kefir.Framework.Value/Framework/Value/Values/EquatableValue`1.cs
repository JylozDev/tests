namespace Framework.Value.Values;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class EquatableValue : PrimitiveValue<T>
{

	protected EquatableValue`1(T value) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

}

