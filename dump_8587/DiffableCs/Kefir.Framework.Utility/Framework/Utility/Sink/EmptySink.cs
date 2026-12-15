namespace Framework.Utility.Sink;

public class EmptySink : ISink, IDisposable
{

	public EmptySink() { }

	public override void Dispose() { }

	public override ValueTask Write(ReadOnlyMemory<Byte> message) { }

}

