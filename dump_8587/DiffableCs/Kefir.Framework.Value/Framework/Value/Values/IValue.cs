namespace Framework.Value.Values;

[DefaultMember("Item")]
[NullableContext(1)]
public interface IValue
{
	public static readonly BoolValue True; //Field offset: 0x0
	public static readonly BoolValue False; //Field offset: 0x8
	public static readonly NullValue Null; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 0
	}

	public bool IsNull
	{
		 get { } //Length: 0
	}

	public IValue Item
	{
		 get { } //Length: 0
	}

	public IValue Item
	{
		 get { } //Length: 0
	}

	public IEnumerable<String> Keys
	{
		 get { } //Length: 0
	}

	private static IValue() { }

	public bool AsBool() { }

	public byte AsByte() { }

	public Byte[] AsByteArray() { }

	public IEnumerable<KeyValuePair`2<String, IValue>> AsDictionary() { }

	public double AsDouble() { }

	public float AsFloat() { }

	public int AsInt() { }

	public IReadOnlyList<IValue> AsList() { }

	public long AsLong() { }

	public IEnumerable<KeyValuePair`2<IValue, IValue>> AsMap() { }

	public short AsShort() { }

	public string AsString() { }

	public bool Contains(IValue key) { }

	public bool Contains(string key) { }

	public int get_Count() { }

	public bool get_IsNull() { }

	public IValue get_Item(string key) { }

	public IValue get_Item(IValue key) { }

	public IEnumerable<String> get_Keys() { }

	public string ToString() { }

	public bool TryAsBool(out bool value) { }

	public bool TryAsByte(out byte value) { }

	public bool TryAsByteArray(out Byte[] bytes) { }

	public IEnumerable<KeyValuePair`2<String, IValue>> TryAsDictionary() { }

	public bool TryAsDouble(out double value) { }

	public bool TryAsFloat(out float value) { }

	public bool TryAsInt(out int value) { }

	public bool TryAsList(out IReadOnlyList<IValue>& values) { }

	public bool TryAsLong(out long value) { }

	public IEnumerable<KeyValuePair`2<IValue, IValue>> TryAsMap() { }

	public bool TryAsShort(out short value) { }

	public bool TryAsString(out string value) { }

	public IValue TryGetNode(string key) { }

	public IValue TryGetNode(IValue key) { }

	public bool TryGetValue(string key, out IValue value) { }

	public bool TryGetValue(IValue key, out IValue value) { }

	public void Write(IStream stream) { }

}

