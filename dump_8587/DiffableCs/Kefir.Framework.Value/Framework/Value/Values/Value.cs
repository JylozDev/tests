namespace Framework.Value.Values;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public abstract class Value : IValue
{

	public abstract int Count
	{
		 get { } //Length: 0
	}

	public abstract bool IsNull
	{
		 get { } //Length: 0
	}

	public abstract IValue Item
	{
		 get { } //Length: 0
	}

	public abstract IValue Item
	{
		 get { } //Length: 0
	}

	public abstract IEnumerable<String> Keys
	{
		 get { } //Length: 0
	}

	protected Value() { }

	public abstract bool AsBool() { }

	public abstract byte AsByte() { }

	public abstract Byte[] AsByteArray() { }

	public abstract IEnumerable<KeyValuePair`2<String, IValue>> AsDictionary() { }

	public abstract double AsDouble() { }

	public abstract float AsFloat() { }

	public abstract int AsInt() { }

	public abstract IReadOnlyList<IValue> AsList() { }

	public abstract long AsLong() { }

	public abstract IEnumerable<KeyValuePair`2<IValue, IValue>> AsMap() { }

	public abstract short AsShort() { }

	public abstract string AsString() { }

	public abstract bool Contains(IValue key) { }

	public abstract bool Contains(string key) { }

	public abstract int get_Count() { }

	public abstract bool get_IsNull() { }

	public abstract IValue get_Item(string key) { }

	public abstract IValue get_Item(IValue key) { }

	public abstract IEnumerable<String> get_Keys() { }

	public abstract bool TryAsBool(out bool value) { }

	public abstract bool TryAsByte(out byte value) { }

	public abstract bool TryAsByteArray(out Byte[] bytes) { }

	public abstract IEnumerable<KeyValuePair`2<String, IValue>> TryAsDictionary() { }

	public abstract bool TryAsDouble(out double value) { }

	public abstract bool TryAsFloat(out float value) { }

	public abstract bool TryAsInt(out int value) { }

	public abstract bool TryAsList(out IReadOnlyList<IValue>& values) { }

	public abstract bool TryAsLong(out long value) { }

	public abstract IEnumerable<KeyValuePair`2<IValue, IValue>> TryAsMap() { }

	public abstract bool TryAsShort(out short value) { }

	public abstract bool TryAsString(out string value) { }

	public abstract IValue TryGetNode(IValue key) { }

	public abstract IValue TryGetNode(string key) { }

	public abstract bool TryGetValue(string key, out IValue value) { }

	public abstract bool TryGetValue(IValue key, out IValue value) { }

	public abstract void Write(IStream stream) { }

}

