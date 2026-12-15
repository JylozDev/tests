namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IInt64Decoder
{

	public long Read(Byte[] bytes, int offset, out int readSize) { }

}

