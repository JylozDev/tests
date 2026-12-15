namespace Framework.Value.Values;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class StructValue : EquatableValue<T>
{

	protected StructValue`1(T value) { }

	public virtual Byte[] AsByteArray() { }

	public virtual bool TryAsBool(out bool value) { }

	public virtual bool TryAsByte(out byte value) { }

	public virtual bool TryAsByteArray(out Byte[] bytes) { }

	public virtual bool TryAsDouble(out double value) { }

	public virtual bool TryAsFloat(out float value) { }

	public virtual bool TryAsInt(out int value) { }

	public virtual bool TryAsLong(out long value) { }

	public virtual bool TryAsShort(out short value) { }

	public virtual bool TryAsString(out string value) { }

}

