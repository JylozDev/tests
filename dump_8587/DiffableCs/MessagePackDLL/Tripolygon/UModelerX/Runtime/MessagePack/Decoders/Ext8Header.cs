namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class Ext8Header : IExtHeaderDecoder
{
	internal static readonly IExtHeaderDecoder Instance; //Field offset: 0x0

	private static Ext8Header() { }

	private Ext8Header() { }

	public override ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

