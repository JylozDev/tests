namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixExt8Header : IExtHeaderDecoder
{
	internal static readonly IExtHeaderDecoder Instance; //Field offset: 0x0

	private static FixExt8Header() { }

	private FixExt8Header() { }

	public override ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

