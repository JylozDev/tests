namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IInt16Decoder
{

	public short Read(Byte[] bytes, int offset, out int readSize) { }

}

