namespace Framework.Value.Values;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class NullValue : Value
{
	public static readonly NullValue Instance; //Field offset: 0x0

	public virtual int Count
	{
		 get { } //Length: 3
	}

	public virtual bool IsNull
	{
		 get { } //Length: 3
	}

	public virtual IValue Item
	{
		 get { } //Length: 62
	}

	public virtual IValue Item
	{
		 get { } //Length: 62
	}

	public virtual IEnumerable<String> Keys
	{
		 get { } //Length: 152
	}

	private static NullValue() { }

	private NullValue() { }

	public virtual bool AsBool() { }

	public virtual byte AsByte() { }

	public virtual Byte[] AsByteArray() { }

	public virtual IEnumerable<KeyValuePair`2<String, IValue>> AsDictionary() { }

	public virtual double AsDouble() { }

	public virtual float AsFloat() { }

	public virtual int AsInt() { }

	public virtual IReadOnlyList<IValue> AsList() { }

	public virtual long AsLong() { }

	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> AsMap() { }

	public virtual short AsShort() { }

	public virtual string AsString() { }

	public virtual bool Contains(string key) { }

	public virtual bool Contains(IValue key) { }

	public virtual int get_Count() { }

	public virtual bool get_IsNull() { }

	public virtual IValue get_Item(IValue key) { }

	public virtual IValue get_Item(string key) { }

	public virtual IEnumerable<String> get_Keys() { }

	public virtual string ToString() { }

	public virtual bool TryAsBool(out bool value) { }

	public virtual bool TryAsByte(out byte value) { }

	public virtual bool TryAsByteArray(out Byte[] bytes) { }

	public virtual IEnumerable<KeyValuePair`2<String, IValue>> TryAsDictionary() { }

	public virtual bool TryAsDouble(out double value) { }

	public virtual bool TryAsFloat(out float value) { }

	public virtual bool TryAsInt(out int value) { }

	public virtual bool TryAsList(out IReadOnlyList<IValue>& values) { }

	public virtual bool TryAsLong(out long value) { }

	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> TryAsMap() { }

	public virtual bool TryAsShort(out short value) { }

	public virtual bool TryAsString(out string value) { }

	public virtual IValue TryGetNode(IValue key) { }

	public virtual IValue TryGetNode(string key) { }

	public virtual bool TryGetValue(IValue key, out IValue value) { }

	public virtual bool TryGetValue(string key, out IValue value) { }

	public virtual void Write(IStream stream) { }

}

