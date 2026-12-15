namespace Framework.Value.Values;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ByteArrayValue : PrimitiveValue<Byte[]>
{

	public ByteArrayValue(Byte[] value) { }

	public virtual bool AsBool() { }

	public virtual byte AsByte() { }

	public virtual Byte[] AsByteArray() { }

	public virtual double AsDouble() { }

	public virtual float AsFloat() { }

	public virtual int AsInt() { }

	public virtual long AsLong() { }

	public virtual short AsShort() { }

	public virtual string AsString() { }

	public virtual string ToString() { }

	public virtual bool TryAsBool(out bool value) { }

	public virtual bool TryAsByte(out byte value) { }

	public virtual bool TryAsByteArray(out Byte[] bytes) { }

	public virtual bool TryAsDouble(out double value) { }

	public virtual bool TryAsFloat(out float value) { }

	public virtual bool TryAsInt(out int value) { }

	public virtual bool TryAsLong(out long value) { }

	public virtual bool TryAsShort(out short value) { }

	public virtual bool TryAsString(out string value) { }

	public virtual void Write(IStream stream) { }

}

