namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IBytesDecoder
{

	public Byte[] Read(Byte[] bytes, int offset, out int readSize) { }

}

