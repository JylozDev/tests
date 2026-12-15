namespace Framework.Utility.Sink;

public class ConsoleSink : ISink, IDisposable
{
	[Nullable(1)]
	private readonly Stream _stream; //Field offset: 0x10

	public ConsoleSink() { }

	public override void Dispose() { }

	public override ValueTask Write(ReadOnlyMemory<Byte> message) { }

}

