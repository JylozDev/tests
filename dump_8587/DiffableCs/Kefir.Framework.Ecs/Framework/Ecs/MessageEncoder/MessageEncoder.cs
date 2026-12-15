namespace Framework.Ecs.MessageEncoder;

[Nullable(0)]
[NullableContext(1)]
public class MessageEncoder : IMessageEncoder, IDisposable
{
	private readonly IPooledBinaryWriteStream _stream; //Field offset: 0x10
	private readonly IWriteBinarySerializer _serializer; //Field offset: 0x18

	public MessageEncoder(IWriteBinarySerializer serializer) { }

	public override void Dispose() { }

	public override IMemoryOwner<Byte> Encode(IMessage message) { }

}

