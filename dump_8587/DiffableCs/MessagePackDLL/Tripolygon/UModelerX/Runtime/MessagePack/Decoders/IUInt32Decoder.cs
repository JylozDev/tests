namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IUInt32Decoder
{

	public uint Read(Byte[] bytes, int offset, out int readSize) { }

}

