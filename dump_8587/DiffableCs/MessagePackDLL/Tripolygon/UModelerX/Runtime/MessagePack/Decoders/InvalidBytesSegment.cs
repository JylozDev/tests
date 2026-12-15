namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class InvalidBytesSegment : IBytesSegmentDecoder
{
	internal static readonly IBytesSegmentDecoder Instance; //Field offset: 0x0

	private static InvalidBytesSegment() { }

	private InvalidBytesSegment() { }

	public override ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

