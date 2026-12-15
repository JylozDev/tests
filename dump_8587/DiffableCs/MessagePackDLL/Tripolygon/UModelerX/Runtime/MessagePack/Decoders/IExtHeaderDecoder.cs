namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IExtHeaderDecoder
{

	public ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

