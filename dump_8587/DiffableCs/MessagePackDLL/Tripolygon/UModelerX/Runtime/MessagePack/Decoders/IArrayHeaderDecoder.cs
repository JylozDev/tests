namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IArrayHeaderDecoder
{

	public uint Read(Byte[] bytes, int offset, out int readSize) { }

}

