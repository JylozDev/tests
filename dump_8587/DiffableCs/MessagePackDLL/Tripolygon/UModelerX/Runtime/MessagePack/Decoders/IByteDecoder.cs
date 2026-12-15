namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IByteDecoder
{

	public byte Read(Byte[] bytes, int offset, out int readSize) { }

}

