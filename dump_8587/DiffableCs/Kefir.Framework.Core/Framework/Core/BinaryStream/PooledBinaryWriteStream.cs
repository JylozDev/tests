namespace Framework.Core.BinaryStream;

public class PooledBinaryWriteStream : BinaryWriteStream, IPooledBinaryWriteStream, IBinaryWriteStream, IDisposable
{
	[Nullable(1)]
	private readonly IPooledBufferProvider<Byte> _bufferProvider; //Field offset: 0x30

	public PooledBinaryWriteStream(int capacity = 2048) { }

	[NullableContext(1)]
	public PooledBinaryWriteStream(IPooledBufferProvider<Byte> bufferProvider) { }

	[NullableContext(1)]
	public override IMemoryOwner<Byte> Detach() { }

	public override void Dispose() { }

}

