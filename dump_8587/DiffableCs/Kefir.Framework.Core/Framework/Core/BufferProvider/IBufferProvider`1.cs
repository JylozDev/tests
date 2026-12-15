namespace Framework.Core.BufferProvider;

[NullableContext(2)]
public interface IBufferProvider
{

	public Span<T> GetSpan(int size) { }

}

