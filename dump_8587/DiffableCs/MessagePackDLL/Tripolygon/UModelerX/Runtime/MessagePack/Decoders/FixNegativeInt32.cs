namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixNegativeInt32 : IInt32Decoder
{
	internal static readonly IInt32Decoder Instance; //Field offset: 0x0

	private static FixNegativeInt32() { }

	private FixNegativeInt32() { }

	public override int Read(Byte[] bytes, int offset, out int readSize) { }

}

