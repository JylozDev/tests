namespace Framework.Value.Values;

[Nullable(0)]
[NullableContext(1)]
public class BoolValue : StructValue<Boolean>
{
	public static readonly BoolValue True; //Field offset: 0x0
	public static readonly BoolValue False; //Field offset: 0x8

	private static BoolValue() { }

	private BoolValue(bool value) { }

	public virtual bool AsBool() { }

	public virtual byte AsByte() { }

	public virtual double AsDouble() { }

	public virtual float AsFloat() { }

	public virtual int AsInt() { }

	public virtual long AsLong() { }

	public virtual short AsShort() { }

	public virtual string AsString() { }

	public virtual void Write(IStream stream) { }

}

