namespace CommunityToolkit.HighPerformance;

[Extension]
public static class StreamExtensions
{

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[Obsolete("This API is only available for binary compatibility, but Stream.Read should be used instead.")]
	public static int Read(Stream stream, Span<Byte> buffer) { }

	[Extension]
	public static T Read(Stream stream) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[Obsolete("This API is only available for binary compatibility, but Stream.ReadAsync should be used instead.")]
	public static ValueTask<Int32> ReadAsync(Stream stream, Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	private static void ThrowEndOfStreamException() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[Obsolete("This API is only available for binary compatibility, but Stream.Write should be used instead.")]
	public static void Write(Stream stream, ReadOnlySpan<Byte> buffer) { }

	[Extension]
	public static void Write(Stream stream, in T value) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Extension]
	[Obsolete("This API is only available for binary compatibility, but Stream.WriteAsync should be used instead.")]
	public static ValueTask WriteAsync(Stream stream, ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

}

