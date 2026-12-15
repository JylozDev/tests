namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal interface IExtDecoder
{

	public ExtensionResult Read(Byte[] bytes, int offset, out int readSize) { }

}

