namespace System.IO.Pipelines;

public abstract class PipeWriter : IBufferWriter<Byte>
{

	public override long UnflushedBytes
	{
		 get { } //Length: 39
	}

	protected PipeWriter() { }

	public abstract void Advance(int bytes) { }

	public override long get_UnflushedBytes() { }

	public abstract Memory<Byte> GetMemory(int sizeHint = 0) { }

	public abstract Span<Byte> GetSpan(int sizeHint = 0) { }

}

