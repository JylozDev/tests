namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class NilString : IStringDecoder
{
	internal static readonly IStringDecoder Instance; //Field offset: 0x0

	private static NilString() { }

	private NilString() { }

	public override string Read(Byte[] bytes, int offset, out int readSize) { }

}

