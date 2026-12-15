namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixArrayHeader : IArrayHeaderDecoder
{
	internal static readonly IArrayHeaderDecoder Instance; //Field offset: 0x0

	private static FixArrayHeader() { }

	private FixArrayHeader() { }

	public override uint Read(Byte[] bytes, int offset, out int readSize) { }

}

