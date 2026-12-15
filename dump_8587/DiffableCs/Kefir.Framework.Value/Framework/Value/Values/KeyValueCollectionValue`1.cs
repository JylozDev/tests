namespace Framework.Value.Values;

[Nullable(0)]
[NullableContext(1)]
public abstract class KeyValueCollectionValue : CompositeValue
{
	protected readonly IReadOnlyDictionary<T, IValue> _items; //Field offset: 0x0

	public virtual int Count
	{
		 get { } //Length: 70
	}

	protected KeyValueCollectionValue`1(IReadOnlyDictionary<T, IValue> items) { }

	public virtual IReadOnlyList<IValue> AsList() { }

	public virtual int get_Count() { }

	public virtual IEnumerable<KeyValuePair`2<String, IValue>> TryAsDictionary() { }

	public virtual bool TryAsList(out IReadOnlyList<IValue>& values) { }

	public virtual IEnumerable<KeyValuePair`2<IValue, IValue>> TryAsMap() { }

}

