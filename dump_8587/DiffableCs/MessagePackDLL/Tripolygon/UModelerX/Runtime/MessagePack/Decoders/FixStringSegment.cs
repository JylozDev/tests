namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixStringSegment : IStringSegmentDecoder
{
	internal static readonly IStringSegmentDecoder Instance; //Field offset: 0x0

	private static FixStringSegment() { }

	private FixStringSegment() { }

	public override ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

