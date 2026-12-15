namespace Framework.Ecs.MessageDecoder;

public class MessageDecoder : IMessageDecoder
{
	[Nullable(1)]
	private readonly Func<String, IMessage> _factory; //Field offset: 0x10
	[Nullable(1)]
	private readonly IReadBinarySerializer _serializer; //Field offset: 0x18

	[NullableContext(1)]
	public MessageDecoder(Func<String, IMessage> factory, IReadBinarySerializer serializer) { }

	public override bool TryDecode(ReadOnlyMemory<Byte> memory, out IMessage message) { }

}

