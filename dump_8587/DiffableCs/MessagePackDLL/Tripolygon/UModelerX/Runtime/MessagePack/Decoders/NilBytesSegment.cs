namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class NilBytesSegment : IBytesSegmentDecoder
{
	internal static readonly IBytesSegmentDecoder Instance; //Field offset: 0x0

	private static NilBytesSegment() { }

	private NilBytesSegment() { }

	public override ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

