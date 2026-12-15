namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal class ImmutableSortedDictionaryBuilderDebuggerProxy
{
	private readonly Builder<TKey, TValue> _map; //Field offset: 0x0
	private KeyValuePair<TKey, TValue>[] _contents; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	public KeyValuePair<TKey, TValue>[] Contents
	{
		 get { } //Length: 134
	}

	public ImmutableSortedDictionaryBuilderDebuggerProxy`2(Builder<TKey, TValue> map) { }

	public KeyValuePair<TKey, TValue>[] get_Contents() { }

}

