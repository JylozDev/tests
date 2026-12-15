namespace Framework.Utility.Sink;

public interface ISink : IDisposable
{

	public ValueTask Write(ReadOnlyMemory<Byte> message) { }

}

