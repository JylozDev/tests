namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixNegativeInt64 : IInt64Decoder
{
	internal static readonly IInt64Decoder Instance; //Field offset: 0x0

	private static FixNegativeInt64() { }

	private FixNegativeInt64() { }

	public override long Read(Byte[] bytes, int offset, out int readSize) { }

}

