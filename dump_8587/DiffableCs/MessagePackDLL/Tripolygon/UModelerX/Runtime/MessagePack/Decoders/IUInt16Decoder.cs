namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IUInt16Decoder
{

	public ushort Read(Byte[] bytes, int offset, out int readSize) { }

}

