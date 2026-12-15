namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface ISingleDecoder
{

	public float Read(Byte[] bytes, int offset, out int readSize) { }

}

