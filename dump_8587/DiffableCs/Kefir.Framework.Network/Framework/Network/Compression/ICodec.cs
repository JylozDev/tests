namespace Framework.Network.Compression;

public interface ICodec
{

	public int Compress(ReadOnlySpan<Byte> source, Span<Byte> destination) { }

	public int Decompress(ReadOnlySpan<Byte> source, Span<Byte> destination) { }

}

