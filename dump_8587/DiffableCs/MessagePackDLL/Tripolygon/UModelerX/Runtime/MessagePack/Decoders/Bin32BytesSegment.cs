namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class Bin32BytesSegment : IBytesSegmentDecoder
{
	internal static readonly IBytesSegmentDecoder Instance; //Field offset: 0x0

	private static Bin32BytesSegment() { }

	private Bin32BytesSegment() { }

	public override ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

