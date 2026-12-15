namespace Framework.Ecs.MessageEncoder;

public interface IMessageEncoder : IDisposable
{

	[NullableContext(1)]
	public IMemoryOwner<Byte> Encode(IMessage message) { }

}

