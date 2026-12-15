namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface ISByteDecoder
{

	public sbyte Read(Byte[] bytes, int offset, out int readSize) { }

}

