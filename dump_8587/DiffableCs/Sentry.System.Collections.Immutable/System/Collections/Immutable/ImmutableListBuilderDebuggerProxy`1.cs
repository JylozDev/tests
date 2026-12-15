namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal class ImmutableListBuilderDebuggerProxy
{
	private readonly Builder<T> _list; //Field offset: 0x0
	private T[] _cachedContents; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	public T[] Contents
	{
		 get { } //Length: 134
	}

	public ImmutableListBuilderDebuggerProxy`1(Builder<T> builder) { }

	public T[] get_Contents() { }

}

