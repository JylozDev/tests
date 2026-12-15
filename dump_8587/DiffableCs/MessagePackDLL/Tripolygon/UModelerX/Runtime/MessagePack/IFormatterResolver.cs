namespace Tripolygon.UModelerX.Runtime.MessagePack;

public interface IFormatterResolver
{

	public IMessagePackFormatter<T> GetFormatter() { }

}

