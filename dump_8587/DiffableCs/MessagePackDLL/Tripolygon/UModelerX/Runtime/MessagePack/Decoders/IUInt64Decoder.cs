namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IUInt64Decoder
{

	public ulong Read(Byte[] bytes, int offset, out int readSize) { }

}

