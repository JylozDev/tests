namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class NilStringSegment : IStringSegmentDecoder
{
	internal static readonly IStringSegmentDecoder Instance; //Field offset: 0x0

	private static NilStringSegment() { }

	private NilStringSegment() { }

	public override ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

