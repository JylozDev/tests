namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ImmutableArrayBuilderDebuggerProxy
{
	private readonly Builder<T> _builder; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	public T[] A
	{
		 get { } //Length: 46
	}

	public ImmutableArrayBuilderDebuggerProxy`1(Builder<T> builder) { }

	public T[] get_A() { }

}

