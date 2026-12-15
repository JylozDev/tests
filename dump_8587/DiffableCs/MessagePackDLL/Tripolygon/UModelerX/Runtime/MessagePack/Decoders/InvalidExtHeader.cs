namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class InvalidExtHeader : IExtHeaderDecoder
{
	internal static readonly IExtHeaderDecoder Instance; //Field offset: 0x0

	private static InvalidExtHeader() { }

	private InvalidExtHeader() { }

	public override ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

