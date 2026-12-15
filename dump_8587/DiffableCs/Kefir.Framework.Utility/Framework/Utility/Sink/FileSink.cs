namespace Framework.Utility.Sink;

public class FileSink : ISink, IDisposable
{
	[Nullable(1)]
	private readonly FileStream _stream; //Field offset: 0x10

	[NullableContext(1)]
	public FileSink(string path) { }

	public override void Dispose() { }

	public override ValueTask Write(ReadOnlyMemory<Byte> message) { }

}

