namespace CommunityToolkit.HighPerformance.Streams;

[Nullable(0)]
[NullableContext(1)]
internal static class MemoryStream
{

	[NullableContext(0)]
	public static Stream Create(ReadOnlyMemory<Byte> memory, bool isReadOnly) { }

	public static Stream Create(IMemoryOwner<Byte> memoryOwner) { }

	public static Exception GetNotSupportedException() { }

	public static void ThrowArgumentExceptionForEndOfStreamOnWrite() { }

	private static void ThrowArgumentExceptionForLength() { }

	public static long ThrowArgumentExceptionForSeekOrigin() { }

	private static void ThrowArgumentNullExceptionForBuffer() { }

	private static void ThrowArgumentOutOfRangeExceptionForCount() { }

	private static void ThrowArgumentOutOfRangeExceptionForOffset() { }

	private static void ThrowArgumentOutOfRangeExceptionForPosition() { }

	public static void ThrowNotSupportedException() { }

	private static Stream ThrowNotSupportedExceptionForInvalidMemory() { }

	private static void ThrowObjectDisposedException() { }

	[NullableContext(2)]
	public static void ValidateBuffer(Byte[] buffer, int offset, int count) { }

	public static void ValidateCanWrite(bool canWrite) { }

	public static void ValidateDisposed(bool disposed) { }

	public static void ValidatePosition(long position, int length) { }

	public static void ValidatePosition(long position, long length) { }

}

