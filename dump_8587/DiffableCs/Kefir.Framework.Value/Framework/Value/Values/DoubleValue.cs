namespace Framework.Value.Values;

public class DoubleValue : FormattableValue<Double>
{

	public DoubleValue(double value) { }

	public virtual bool AsBool() { }

	public virtual byte AsByte() { }

	public virtual double AsDouble() { }

	public virtual float AsFloat() { }

	public virtual int AsInt() { }

	public virtual long AsLong() { }

	public virtual short AsShort() { }

	[NullableContext(1)]
	public virtual void Write(IStream stream) { }

}

