namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IMapHeaderDecoder
{

	public uint Read(Byte[] bytes, int offset, out int readSize) { }

}

