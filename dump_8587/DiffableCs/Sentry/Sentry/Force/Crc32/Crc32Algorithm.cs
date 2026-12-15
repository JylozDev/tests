namespace Sentry.Force.Crc32;

[Nullable(0)]
[NullableContext(1)]
internal class Crc32Algorithm : HashAlgorithm
{
	private static readonly SafeProxy _proxy; //Field offset: 0x0
	private uint _currentCrc; //Field offset: 0x28
	private readonly bool _isBigEndian; //Field offset: 0x2C

	private static Crc32Algorithm() { }

	public Crc32Algorithm() { }

	public Crc32Algorithm(bool isBigEndian = true) { }

	public static uint Append(uint initial, Byte[] input, int offset, int length) { }

	public static uint Append(uint initial, Byte[] input) { }

	private static uint AppendInternal(uint initial, Byte[] input, int offset, int length) { }

	public static uint Compute(Byte[] input, int offset, int length) { }

	public static uint Compute(Byte[] input) { }

	public static uint ComputeAndWriteToEnd(Byte[] input, int offset, int length) { }

	public static uint ComputeAndWriteToEnd(Byte[] input) { }

	protected virtual void HashCore(Byte[] input, int offset, int length) { }

	protected virtual Byte[] HashFinal() { }

	public virtual void Initialize() { }

	public static bool IsValidWithCrcAtEnd(Byte[] input, int offset, int lengthWithCrc) { }

	public static bool IsValidWithCrcAtEnd(Byte[] input) { }

}

