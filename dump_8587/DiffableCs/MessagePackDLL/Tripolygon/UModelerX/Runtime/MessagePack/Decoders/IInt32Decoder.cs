namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IInt32Decoder
{

	public int Read(Byte[] bytes, int offset, out int readSize) { }

}

