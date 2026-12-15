namespace System.Reflection.Internal;

[Extension]
internal static class StreamExtensions
{
	internal const int StreamCopyBufferSize = 81920; //Field offset: 0x0

	[Extension]
	internal static void CopyTo(Stream source, Byte* destination, int size) { }

	[NullableContext(1)]
	internal static int GetAndValidateSize(Stream stream, int size, string streamParameterName) { }

	[Extension]
	[NullableContext(1)]
	internal static int TryReadAll(Stream stream, Byte[] buffer, int offset, int count) { }

}

