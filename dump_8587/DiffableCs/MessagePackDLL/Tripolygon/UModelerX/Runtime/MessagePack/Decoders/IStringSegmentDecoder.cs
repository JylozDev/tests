namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IStringSegmentDecoder
{

	public ArraySegment<Byte> Read(Byte[] bytes, int offset, out int readSize) { }

}

