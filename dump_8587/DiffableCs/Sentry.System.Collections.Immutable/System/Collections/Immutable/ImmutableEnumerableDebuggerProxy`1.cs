namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal class ImmutableEnumerableDebuggerProxy
{
	private readonly IEnumerable<T> _enumerable; //Field offset: 0x0
	private T[] _cachedContents; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	public T[] Contents
	{
		 get { } //Length: 84
	}

	public ImmutableEnumerableDebuggerProxy`1(IEnumerable<T> enumerable) { }

	public T[] get_Contents() { }

}

