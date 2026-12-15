namespace Framework.Core.BinaryStream;

public interface IPooledBinaryWriteStream : IBinaryWriteStream, IDisposable
{

	[NullableContext(1)]
	public IMemoryOwner<Byte> Detach() { }

}

