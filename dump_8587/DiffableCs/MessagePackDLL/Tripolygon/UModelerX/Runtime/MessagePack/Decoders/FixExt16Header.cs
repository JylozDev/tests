namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixExt16Header : IExtHeaderDecoder
{
	internal static readonly IExtHeaderDecoder Instance; //Field offset: 0x0

	private static FixExt16Header() { }

	private FixExt16Header() { }

	public override ExtensionHeader Read(Byte[] bytes, int offset, out int readSize) { }

}

