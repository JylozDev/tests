namespace Sentry.Force.Crc32;

[Nullable(0)]
[NullableContext(1)]
internal class SafeProxy
{
	private const uint Poly = 3988292384; //Field offset: 0x0
	private readonly UInt32[] _table; //Field offset: 0x10

	internal SafeProxy() { }

	public uint Append(uint crc, Byte[] input, int offset, int length) { }

	protected void Init(uint poly) { }

}

