namespace Framework.MessagePack.Decoder;

public class MessagePackDecoder : Decoder
{
	private const byte _nilValue = 192; //Field offset: 0x0
	private const byte _bin8 = 196; //Field offset: 0x0
	private const byte _str32 = 219; //Field offset: 0x0
	private const byte _str16 = 218; //Field offset: 0x0
	private const byte _str8 = 217; //Field offset: 0x0
	private const byte _map32 = 223; //Field offset: 0x0
	private const byte _map16 = 222; //Field offset: 0x0
	private const byte _array32 = 221; //Field offset: 0x0
	private const byte _array16 = 220; //Field offset: 0x0
	private const byte _real64 = 203; //Field offset: 0x0
	private const byte _bin16 = 197; //Field offset: 0x0
	private const byte _real32 = 202; //Field offset: 0x0
	private const byte _signedInt64 = 211; //Field offset: 0x0
	private const byte _unsignedInt32 = 206; //Field offset: 0x0
	private const byte _signedInt32 = 210; //Field offset: 0x0
	private const byte _unsignedInt16 = 205; //Field offset: 0x0
	private const byte _signedInt16 = 209; //Field offset: 0x0
	private const byte _unsignedInt8 = 204; //Field offset: 0x0
	private const byte _signedInt8 = 208; //Field offset: 0x0
	private const byte _falseValue = 194; //Field offset: 0x0
	private const byte _trueValue = 195; //Field offset: 0x0
	private const byte _unsignedInt64 = 207; //Field offset: 0x0
	private const byte _bin32 = 198; //Field offset: 0x0

	public MessagePackDecoder() { }

	private static IValue Array(ref ReadOnlySpan<Byte>& data, long length) { }

	private static IValue Array16(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Array32(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Bin(ref ReadOnlySpan<Byte>& data, long length) { }

	private static IValue Bin16(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Bin32(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Bin8(ref ReadOnlySpan<Byte>& data) { }

	public virtual IValue Decode(ReadOnlySpan<Byte> data) { }

	private static IValue Decode(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Map(ref ReadOnlySpan<Byte>& data, long length) { }

	private static IValue Map16(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Map32(ref ReadOnlySpan<Byte>& data) { }

	[NullableContext(1)]
	private static IValue NegativeFixNum(int code) { }

	[NullableContext(1)]
	private static IValue PositiveFixNum(int value) { }

	private static byte ReadByte(ref ReadOnlySpan<Byte>& data) { }

	private static ReadOnlySpan<Byte> ReadBytes(ref ReadOnlySpan<Byte>& data, long length) { }

	private static ushort ReadUInt16(ref ReadOnlySpan<Byte>& data) { }

	private static uint ReadUInt32(ref ReadOnlySpan<Byte>& data) { }

	private static ulong ReadUInt64(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Real32(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Real64(ref ReadOnlySpan<Byte>& data) { }

	private static IValue SignedInt16(ref ReadOnlySpan<Byte>& data) { }

	private static IValue SignedInt32(ref ReadOnlySpan<Byte>& data) { }

	private static IValue SignedInt64(ref ReadOnlySpan<Byte>& data) { }

	private static IValue SignedInt8(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Str(ref ReadOnlySpan<Byte>& data, long length) { }

	private static IValue Str16(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Str32(ref ReadOnlySpan<Byte>& data) { }

	private static IValue Str8(ref ReadOnlySpan<Byte>& data) { }

	private static IValue UnsignedInt16(ref ReadOnlySpan<Byte>& data) { }

	private static IValue UnsignedInt32(ref ReadOnlySpan<Byte>& data) { }

	private static IValue UnsignedInt64(ref ReadOnlySpan<Byte>& data) { }

	private static IValue UnsignedInt8(ref ReadOnlySpan<Byte>& data) { }

}

