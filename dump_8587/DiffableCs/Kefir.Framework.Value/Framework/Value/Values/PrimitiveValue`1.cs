namespace Framework.Value.Values;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public abstract class PrimitiveValue : Value
{
	protected readonly T _value; //Field offset: 0x0

	public virtual int Count
	{
		 get { } //Length: 57
	}

	public virtual bool IsNull
	{
		 get { } //Length: 3
	}

	public virtual IValue Item
	{
		 get { } //Length: 57
	}

	public virtual IValue Item
	{
		 get { } //Length: 57
	}

	public virtual IEnumerable<String> Keys
	{
		 get { } //Length: 57
	}

	protected PrimitiveValue`1(T value) { }

	public virtual IEnumerable<KeyValuePair`2<String, IValue>> AsDictionary() { }

	public virtual IReadOnlyList<IValue> AsList() { }

	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> AsMap() { }

	public virtual bool Contains(IValue key) { }

	public virtual bool Contains(string key) { }

	public virtual int get_Count() { }

	public virtual bool get_IsNull() { }

	public virtual IValue get_Item(string key) { }

	public virtual IValue get_Item(IValue key) { }

	public virtual IEnumerable<String> get_Keys() { }

	public virtual string ToString() { }

	public virtual IEnumerable<KeyValuePair`2<String, IValue>> TryAsDictionary() { }

	public virtual bool TryAsList(out IReadOnlyList<IValue>& values) { }

	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> TryAsMap() { }

	public virtual IValue TryGetNode(IValue key) { }

	public virtual IValue TryGetNode(string key) { }

	public virtual bool TryGetValue(IValue key, out IValue value) { }

	public virtual bool TryGetValue(string key, out IValue value) { }

}

