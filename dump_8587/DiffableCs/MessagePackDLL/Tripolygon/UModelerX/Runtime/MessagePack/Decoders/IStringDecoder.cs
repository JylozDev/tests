namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IStringDecoder
{

	public string Read(Byte[] bytes, int offset, out int readSize) { }

}

