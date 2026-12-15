namespace Tripolygon.UModelerX.Runtime.MessagePack.Decoders;

internal sealed class FixMapHeader : IMapHeaderDecoder
{
	internal static readonly IMapHeaderDecoder Instance; //Field offset: 0x0

	private static FixMapHeader() { }

	private FixMapHeader() { }

	public override uint Read(Byte[] bytes, int offset, out int readSize) { }

}

