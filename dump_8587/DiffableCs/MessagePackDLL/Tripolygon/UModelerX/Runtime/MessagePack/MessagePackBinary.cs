namespace Tripolygon.UModelerX.Runtime.MessagePack;

public static class MessagePackBinary
{
	private static class StreamDecodeMemoryPool
	{
		[ThreadStatic]
		private static Byte[] buffer; //Field offset: 0x80000000

		public static Byte[] GetBuffer() { }

	}

	private const int MaxSize = 256; //Field offset: 0x0
	private const int ArrayMaxSize = 2147483591; //Field offset: 0x0
	private static readonly IMapHeaderDecoder[] mapHeaderDecoders; //Field offset: 0x0
	private static readonly IArrayHeaderDecoder[] arrayHeaderDecoders; //Field offset: 0x8
	private static readonly IBooleanDecoder[] booleanDecoders; //Field offset: 0x10
	private static readonly IByteDecoder[] byteDecoders; //Field offset: 0x18
	private static readonly IBytesDecoder[] bytesDecoders; //Field offset: 0x20
	private static readonly IBytesSegmentDecoder[] bytesSegmentDecoders; //Field offset: 0x28
	private static readonly ISByteDecoder[] sbyteDecoders; //Field offset: 0x30
	private static readonly ISingleDecoder[] singleDecoders; //Field offset: 0x38
	private static readonly IDoubleDecoder[] doubleDecoders; //Field offset: 0x40
	private static readonly IInt16Decoder[] int16Decoders; //Field offset: 0x48
	private static readonly IInt32Decoder[] int32Decoders; //Field offset: 0x50
	private static readonly IInt64Decoder[] int64Decoders; //Field offset: 0x58
	private static readonly IUInt16Decoder[] uint16Decoders; //Field offset: 0x60
	private static readonly IUInt32Decoder[] uint32Decoders; //Field offset: 0x68
	private static readonly IUInt64Decoder[] uint64Decoders; //Field offset: 0x70
	private static readonly IStringDecoder[] stringDecoders; //Field offset: 0x78
	private static readonly IStringSegmentDecoder[] stringSegmentDecoders; //Field offset: 0x80
	private static readonly IExtDecoder[] extDecoders; //Field offset: 0x88
	private static readonly IExtHeaderDecoder[] extHeaderDecoders; //Field offset: 0x90
	private static readonly IDateTimeDecoder[] dateTimeDecoders; //Field offset: 0x98
	private static readonly IReadNextDecoder[] readNextDecoders; //Field offset: 0xA0
	public static int MaxArrayAllocationSize; //Field offset: 0xA8

	private static MessagePackBinary() { }

	public static void EnsureCapacity(ref Byte[] bytes, int offset, int appendLength) { }

	public static Byte[] FastCloneWithResize(Byte[] array, int newSize) { }

	public static void FastResize(ref Byte[] array, int newSize) { }

	public static int GetArrayHeaderLength(int count) { }

	public static Byte[] GetEncodedStringBytes(string value) { }

	public static int GetExtensionFormatHeaderLength(int dataLength) { }

	public static MessagePackType GetMessagePackType(Byte[] bytes, int offset) { }

	public static bool IsNil(Byte[] bytes, int offset) { }

	public static bool IsNil(Stream stream) { }

	public static int ReadArrayHeader(Stream stream) { }

	public static int ReadArrayHeader(Byte[] bytes, int offset, out int readSize) { }

	public static uint ReadArrayHeaderRaw(Stream stream) { }

	private static uint ReadArrayHeaderRaw(Byte[] bytes, int offset, uint remainingBytes, out int readSize) { }

	public static uint ReadArrayHeaderRaw(Byte[] bytes, int offset, out int readSize) { }

	public static bool ReadBoolean(Byte[] bytes, int offset, out int readSize) { }

	public static bool ReadBoolean(Stream stream) { }

	public static byte ReadByte(Stream stream) { }

	public static byte ReadByte(Byte[] bytes, int offset, out int readSize) { }

	public static Byte[] ReadBytes(Stream stream) { }

	public static Byte[] ReadBytes(Byte[] bytes, int offset, out int readSize) { }

	public static ArraySegment<Byte> ReadBytesSegment(Byte[] bytes, int offset, out int readSize) { }

	public static char ReadChar(Byte[] bytes, int offset, out int readSize) { }

	public static char ReadChar(Stream stream) { }

	public static DateTime ReadDateTime(Byte[] bytes, int offset, out int readSize) { }

	public static DateTime ReadDateTime(Stream stream) { }

	public static double ReadDouble(Stream stream) { }

	public static double ReadDouble(Byte[] bytes, int offset, out int readSize) { }

	public static ExtensionResult ReadExtensionFormat(Stream stream) { }

	public static ExtensionResult ReadExtensionFormat(Byte[] bytes, int offset, out int readSize) { }

	public static ExtensionHeader ReadExtensionFormatHeader(Byte[] bytes, int offset, out int readSize) { }

	public static ExtensionHeader ReadExtensionFormatHeader(Stream stream) { }

	private static void ReadFully(Stream stream, Byte[] bytes, int offset, int readSize) { }

	public static short ReadInt16(Stream stream) { }

	public static short ReadInt16(Byte[] bytes, int offset, out int readSize) { }

	public static int ReadInt32(Byte[] bytes, int offset, out int readSize) { }

	public static int ReadInt32(Stream stream) { }

	public static long ReadInt64(Byte[] bytes, int offset, out int readSize) { }

	public static long ReadInt64(Stream stream) { }

	public static int ReadMapHeader(Byte[] bytes, int offset, out int readSize) { }

	public static int ReadMapHeader(Stream stream) { }

	public static uint ReadMapHeaderRaw(Byte[] bytes, int offset, out int readSize) { }

	private static uint ReadMapHeaderRaw(Byte[] bytes, int offset, uint remainingBytes, out int readSize) { }

	public static uint ReadMapHeaderRaw(Stream stream) { }

	private static int ReadMessageBlockFromStreamCore(Stream stream, ref Byte[] bytes, int offset, bool readOnlySingleMessage) { }

	public static Byte[] ReadMessageBlockFromStreamUnsafe(Stream stream, bool readOnlySingleMessage, out int readSize) { }

	private static Byte[] ReadMessageBlockFromStreamUnsafe(Stream stream) { }

	public static int ReadNext(Stream stream) { }

	public static int ReadNext(Byte[] bytes, int offset) { }

	public static int ReadNextBlock(Stream stream) { }

	public static int ReadNextBlock(Byte[] bytes, int offset) { }

	public static Nil ReadNil(Byte[] bytes, int offset, out int readSize) { }

	public static Nil ReadNil(Stream stream) { }

	public static sbyte ReadSByte(Byte[] bytes, int offset, out int readSize) { }

	public static sbyte ReadSByte(Stream stream) { }

	public static float ReadSingle(Stream stream) { }

	public static float ReadSingle(Byte[] bytes, int offset, out int readSize) { }

	public static string ReadString(Byte[] bytes, int offset, out int readSize) { }

	public static string ReadString(Stream stream) { }

	public static ArraySegment<Byte> ReadStringSegment(Byte[] bytes, int offset, out int readSize) { }

	public static ushort ReadUInt16(Byte[] bytes, int offset, out int readSize) { }

	public static ushort ReadUInt16(Stream stream) { }

	public static uint ReadUInt32(Stream stream) { }

	public static uint ReadUInt32(Byte[] bytes, int offset, out int readSize) { }

	public static ulong ReadUInt64(Stream stream) { }

	public static ulong ReadUInt64(Byte[] bytes, int offset, out int readSize) { }

	private static void ThrowIfNotEnoughBytesRemaining(Stream stream, int length) { }

	internal static void ThrowNotEnoughBytesException() { }

	public static int WriteArrayHeader(ref Byte[] bytes, int offset, int count) { }

	public static int WriteArrayHeader(Stream stream, uint count) { }

	public static int WriteArrayHeader(Stream stream, int count) { }

	public static int WriteArrayHeader(ref Byte[] bytes, int offset, uint count) { }

	public static int WriteArrayHeaderForceArray32Block(ref Byte[] bytes, int offset, uint count) { }

	public static int WriteArrayHeaderForceArray32Block(Stream stream, uint count) { }

	public static int WriteBoolean(Stream stream, bool value) { }

	public static int WriteBoolean(ref Byte[] bytes, int offset, bool value) { }

	public static int WriteByte(ref Byte[] bytes, int offset, byte value) { }

	public static int WriteByte(Stream stream, byte value) { }

	public static int WriteByteForceByteBlock(Stream stream, byte value) { }

	public static int WriteByteForceByteBlock(ref Byte[] bytes, int offset, byte value) { }

	public static int WriteBytes(Stream stream, Byte[] src, int srcOffset, int count) { }

	public static int WriteBytes(Stream stream, Byte[] value) { }

	public static int WriteBytes(ref Byte[] bytes, int offset, Byte[] value) { }

	public static int WriteBytes(ref Byte[] dest, int dstOffset, Byte[] src, int srcOffset, int count) { }

	public static int WriteChar(Stream stream, char value) { }

	public static int WriteChar(ref Byte[] bytes, int offset, char value) { }

	public static int WriteDateTime(ref Byte[] bytes, int offset, DateTime dateTime) { }

	public static int WriteDateTime(Stream stream, DateTime dateTime) { }

	public static int WriteDouble(ref Byte[] bytes, int offset, double value) { }

	public static int WriteDouble(Stream stream, double value) { }

	public static int WriteExtensionFormat(ref Byte[] bytes, int offset, sbyte typeCode, Byte[] data) { }

	public static int WriteExtensionFormat(Stream stream, sbyte typeCode, Byte[] data) { }

	public static int WriteExtensionFormatHeader(Stream stream, sbyte typeCode, int dataLength) { }

	public static int WriteExtensionFormatHeader(ref Byte[] bytes, int offset, sbyte typeCode, int dataLength) { }

	public static int WriteExtensionFormatHeaderForceExt32Block(Stream stream, sbyte typeCode, int dataLength) { }

	public static int WriteExtensionFormatHeaderForceExt32Block(ref Byte[] bytes, int offset, sbyte typeCode, int dataLength) { }

	public static int WriteFixedArrayHeaderUnsafe(ref Byte[] bytes, int offset, int count) { }

	public static int WriteFixedArrayHeaderUnsafe(Stream stream, int count) { }

	public static int WriteFixedMapHeaderUnsafe(Stream stream, int count) { }

	public static int WriteFixedMapHeaderUnsafe(ref Byte[] bytes, int offset, int count) { }

	public static int WriteFixedStringUnsafe(Stream stream, string value, int byteCount) { }

	public static int WriteFixedStringUnsafe(ref Byte[] bytes, int offset, string value, int byteCount) { }

	public static int WriteInt16(Stream stream, short value) { }

	public static int WriteInt16(ref Byte[] bytes, int offset, short value) { }

	public static int WriteInt16ForceInt16Block(ref Byte[] bytes, int offset, short value) { }

	public static int WriteInt16ForceInt16Block(Stream stream, short value) { }

	public static int WriteInt32(ref Byte[] bytes, int offset, int value) { }

	public static int WriteInt32(Stream stream, int value) { }

	public static int WriteInt32ForceInt32Block(Stream stream, int value) { }

	public static int WriteInt32ForceInt32Block(ref Byte[] bytes, int offset, int value) { }

	public static int WriteInt64(Stream stream, long value) { }

	public static int WriteInt64(ref Byte[] bytes, int offset, long value) { }

	public static int WriteInt64ForceInt64Block(ref Byte[] bytes, int offset, long value) { }

	public static int WriteInt64ForceInt64Block(Stream stream, long value) { }

	public static int WriteMapHeader(Stream stream, uint count) { }

	public static int WriteMapHeader(Stream stream, int count) { }

	public static int WriteMapHeader(ref Byte[] bytes, int offset, int count) { }

	public static int WriteMapHeader(ref Byte[] bytes, int offset, uint count) { }

	public static int WriteMapHeaderForceMap32Block(Stream stream, uint count) { }

	public static int WriteMapHeaderForceMap32Block(ref Byte[] bytes, int offset, uint count) { }

	public static int WriteNil(ref Byte[] bytes, int offset) { }

	public static int WriteNil(Stream stream) { }

	public static int WritePositiveFixedIntUnsafe(ref Byte[] bytes, int offset, int value) { }

	public static int WritePositiveFixedIntUnsafe(Stream stream, int value) { }

	public static int WriteRaw(ref Byte[] bytes, int offset, Byte[] rawMessagePackBlock) { }

	public static int WriteSByte(Stream stream, sbyte value) { }

	public static int WriteSByte(ref Byte[] bytes, int offset, sbyte value) { }

	public static int WriteSByteForceSByteBlock(Stream stream, sbyte value) { }

	public static int WriteSByteForceSByteBlock(ref Byte[] bytes, int offset, sbyte value) { }

	public static int WriteSingle(Stream stream, float value) { }

	public static int WriteSingle(ref Byte[] bytes, int offset, float value) { }

	public static int WriteString(Stream stream, string value) { }

	public static int WriteString(ref Byte[] bytes, int offset, string value) { }

	public static int WriteStringBytes(ref Byte[] bytes, int offset, Byte[] utf8stringBytes) { }

	public static int WriteStringBytes(Stream stream, Byte[] utf8stringBytes) { }

	public static int WriteStringForceStr32Block(Stream stream, string value) { }

	public static int WriteStringForceStr32Block(ref Byte[] bytes, int offset, string value) { }

	public static int WriteStringUnsafe(Stream stream, string value, int byteCount) { }

	public static int WriteStringUnsafe(ref Byte[] bytes, int offset, string value, int byteCount) { }

	public static int WriteUInt16(Stream stream, ushort value) { }

	public static int WriteUInt16(ref Byte[] bytes, int offset, ushort value) { }

	public static int WriteUInt16ForceUInt16Block(Stream stream, ushort value) { }

	public static int WriteUInt16ForceUInt16Block(ref Byte[] bytes, int offset, ushort value) { }

	public static int WriteUInt32(Stream stream, uint value) { }

	public static int WriteUInt32(ref Byte[] bytes, int offset, uint value) { }

	public static int WriteUInt32ForceUInt32Block(Stream stream, uint value) { }

	public static int WriteUInt32ForceUInt32Block(ref Byte[] bytes, int offset, uint value) { }

	public static int WriteUInt64(Stream stream, ulong value) { }

	public static int WriteUInt64(ref Byte[] bytes, int offset, ulong value) { }

	public static int WriteUInt64ForceUInt64Block(Stream stream, ulong value) { }

	public static int WriteUInt64ForceUInt64Block(ref Byte[] bytes, int offset, ulong value) { }

}

