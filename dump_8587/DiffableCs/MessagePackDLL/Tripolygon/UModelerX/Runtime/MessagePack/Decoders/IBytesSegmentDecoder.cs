namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IBytesSegmentDecoder
{

	public ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

