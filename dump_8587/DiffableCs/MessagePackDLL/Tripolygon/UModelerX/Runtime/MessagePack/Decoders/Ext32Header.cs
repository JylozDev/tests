namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class Ext32Header : IExtHeaderDecoder
{
	internal static readonly IExtHeaderDecoder Instance; //Field offset: 0x0

	private static Ext32Header() { }

	private Ext32Header() { }

	public override ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

