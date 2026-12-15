namespace Framework.Ecs.MessageDecoder;

public interface IMessageDecoder
{

	public bool TryDecode(ReadOnlyMemory<Byte> memory, out IMessage message) { }

}

