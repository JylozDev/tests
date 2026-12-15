namespace Framework.MessagePack.Stream;

[Nullable(0)]
[NullableContext(1)]
public class MessagePackStream : IStream
{
	private const byte _nilValue = 192; //Field offset: 0x0
	private const byte _bin16 = 197; //Field offset: 0x0
	private const byte _bin8 = 196; //Field offset: 0x0
	private const byte _str32 = 219; //Field offset: 0x0
	private const byte _str16 = 218; //Field offset: 0x0
	private const byte _str8 = 217; //Field offset: 0x0
	private const byte _minimumFixedStr = 160; //Field offset: 0x0
	private const byte _map32 = 223; //Field offset: 0x0
	private const byte _map16 = 222; //Field offset: 0x0
	private const byte _minimumFixedMap = 128; //Field offset: 0x0
	private const byte _array32 = 221; //Field offset: 0x0
	private const byte _array16 = 220; //Field offset: 0x0
	private const byte _bin32 = 198; //Field offset: 0x0
	private const byte _minimumFixedArray = 144; //Field offset: 0x0
	private const byte _real32 = 202; //Field offset: 0x0
	private const byte _unsignedInt64 = 207; //Field offset: 0x0
	private const byte _signedInt64 = 211; //Field offset: 0x0
	private const byte _unsignedInt32 = 206; //Field offset: 0x0
	private const byte _signedInt32 = 210; //Field offset: 0x0
	private const byte _unsignedInt16 = 205; //Field offset: 0x0
	private const byte _signedInt16 = 209; //Field offset: 0x0
	private const byte _unsignedInt8 = 204; //Field offset: 0x0
	private const byte _signedInt8 = 208; //Field offset: 0x0
	private const byte _falseValue = 194; //Field offset: 0x0
	private const byte _trueValue = 195; //Field offset: 0x0
	private const byte _real64 = 203; //Field offset: 0x0
	private readonly IBufferWriter<Byte> _buffer; //Field offset: 0x10

	public MessagePackStream(IBufferWriter<Byte> buffer) { }

	public override void BeginList(uint capacity) { }

	public override void BeginMap(uint capacity) { }

	public override void EndList() { }

	public override void EndMap() { }

	private void PackArrayHeader(uint length) { }

	[NullableContext(0)]
	private void PackBin16(ReadOnlySpan<Byte> value) { }

	[NullableContext(0)]
	private void PackBin32(ReadOnlySpan<Byte> value) { }

	[NullableContext(0)]
	private void PackBin8(ReadOnlySpan<Byte> value) { }

	private void PackFixedStr(string value, int length) { }

	private void PackInt16(long value) { }

	private void PackInt32(long value) { }

	private void PackInt64(long value) { }

	private void PackInt8(long value) { }

	private void PackInteger(long value) { }

	private void PackMapHeader(uint length) { }

	private void PackReal32(float value) { }

	private void PackReal64(double value) { }

	private void PackStr16(string value, int length) { }

	private void PackStr32(string value, int length) { }

	private void PackStr8(string value, int length) { }

	private void PackTinyInteger(long value) { }

	private void PackUInt16(long value) { }

	private void PackUInt32(long value) { }

	private void PackUInt64(long value) { }

	private void PackUInt8(long value) { }

	public override void Write(bool value) { }

	public override void Write(short value) { }

	public override void Write(int value) { }

	public override void Write(byte value) { }

	public override void Write(long value) { }

	public override void Write(double value) { }

	public override void Write(string value) { }

	[NullableContext(0)]
	public override void Write(ReadOnlySpan<Byte> value) { }

	public override void Write(float value) { }

	private void WriteBigEndian(ushort value) { }

	private void WriteBigEndian(uint value) { }

	private void WriteBigEndian(ulong value) { }

	private void WriteByte(byte value) { }

	[NullableContext(0)]
	private void WriteBytes(ReadOnlySpan<Byte> value) { }

	public override void WriteNull() { }

	private void WriteUtf8(string value, int length) { }

}

