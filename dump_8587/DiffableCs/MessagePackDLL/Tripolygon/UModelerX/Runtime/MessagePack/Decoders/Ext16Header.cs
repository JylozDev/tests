namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class Ext16Header : IExtHeaderDecoder
{
	internal static readonly IExtHeaderDecoder Instance; //Field offset: 0x0

	private static Ext16Header() { }

	private Ext16Header() { }

	public override ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

