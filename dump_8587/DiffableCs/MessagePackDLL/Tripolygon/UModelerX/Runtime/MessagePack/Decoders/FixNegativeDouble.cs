namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixNegativeDouble : IDoubleDecoder
{
	internal static readonly IDoubleDecoder Instance; //Field offset: 0x0

	private static FixNegativeDouble() { }

	private FixNegativeDouble() { }

	public override double Read(Byte[] bytes, int offset, out int readSize) { }

}

