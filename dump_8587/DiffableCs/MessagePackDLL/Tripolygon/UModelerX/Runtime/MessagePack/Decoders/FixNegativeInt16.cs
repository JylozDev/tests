namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixNegativeInt16 : IInt16Decoder
{
	internal static readonly IInt16Decoder Instance; //Field offset: 0x0

	private static FixNegativeInt16() { }

	private FixNegativeInt16() { }

	public override short Read(Byte[] bytes, int offset, out int readSize) { }

}

