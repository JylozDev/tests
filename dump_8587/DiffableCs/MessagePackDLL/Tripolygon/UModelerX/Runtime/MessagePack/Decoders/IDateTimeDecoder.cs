namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IDateTimeDecoder
{

	public DateTime Read(Byte[] bytes, int offset, out int readSize) { }

}

