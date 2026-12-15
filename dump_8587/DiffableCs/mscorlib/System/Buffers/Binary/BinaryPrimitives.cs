namespace System.Buffers.Binary;

public static class BinaryPrimitives
{

	public static int ReadInt32LittleEndian(ReadOnlySpan<Byte> source) { }

	[CLSCompliant(False)]
	public static ushort ReadUInt16BigEndian(ReadOnlySpan<Byte> source) { }

	[CLSCompliant(False)]
	public static uint ReadUInt32BigEndian(ReadOnlySpan<Byte> source) { }

	[CLSCompliant(False)]
	public static uint ReadUInt32LittleEndian(ReadOnlySpan<Byte> source) { }

	[CLSCompliant(False)]
	public static ulong ReadUInt64BigEndian(ReadOnlySpan<Byte> source) { }

	[CLSCompliant(False)]
	public static ulong ReadUInt64LittleEndian(ReadOnlySpan<Byte> source) { }

	public static int ReverseEndianness(int value) { }

	[CLSCompliant(False)]
	public static uint ReverseEndianness(uint value) { }

	[CLSCompliant(False)]
	public static ushort ReverseEndianness(ushort value) { }

	[CLSCompliant(False)]
	public static ulong ReverseEndianness(ulong value) { }

	[CLSCompliant(False)]
	public static bool TryWriteUInt32BigEndian(Span<Byte> destination, uint value) { }

	[CLSCompliant(False)]
	public static bool TryWriteUInt64LittleEndian(Span<Byte> destination, ulong value) { }

	public static void WriteInt32LittleEndian(Span<Byte> destination, int value) { }

	[CLSCompliant(False)]
	public static void WriteUInt16BigEndian(Span<Byte> destination, ushort value) { }

	[CLSCompliant(False)]
	public static void WriteUInt32BigEndian(Span<Byte> destination, uint value) { }

	[CLSCompliant(False)]
	public static void WriteUInt64BigEndian(Span<Byte> destination, ulong value) { }

	[CLSCompliant(False)]
	public static void WriteUInt64LittleEndian(Span<Byte> destination, ulong value) { }

}

