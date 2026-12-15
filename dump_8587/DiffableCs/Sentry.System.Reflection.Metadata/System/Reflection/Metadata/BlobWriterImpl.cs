namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal static class BlobWriterImpl
{
	internal const int SingleByteCompressedIntegerMaxValue = 127; //Field offset: 0x0
	internal const int TwoByteCompressedIntegerMaxValue = 16383; //Field offset: 0x0
	internal const int MaxCompressedIntegerValue = 536870911; //Field offset: 0x0
	internal const int MinSignedCompressedIntegerValue = -268435456; //Field offset: 0x0
	internal const int MaxSignedCompressedIntegerValue = 268435455; //Field offset: 0x0

	internal static int GetCompressedIntegerSize(int value) { }

	internal static void WriteCompressedInteger(ref BlobWriter writer, uint value) { }

	internal static void WriteCompressedInteger(BlobBuilder writer, uint value) { }

	internal static void WriteCompressedSignedInteger(ref BlobWriter writer, int value) { }

	internal static void WriteCompressedSignedInteger(BlobBuilder writer, int value) { }

	[NullableContext(2)]
	internal static void WriteConstant(ref BlobWriter writer, object value) { }

	internal static void WriteConstant(BlobBuilder writer, object value) { }

}

