namespace Tripolygon.UModelerX.Runtime.MessagePack;

public static class MessagePackCode
{
	public const byte MinFixInt = 0; //Field offset: 0x0
	public const byte Int8 = 208; //Field offset: 0x0
	public const byte Int16 = 209; //Field offset: 0x0
	public const byte Int32 = 210; //Field offset: 0x0
	public const byte Int64 = 211; //Field offset: 0x0
	public const byte FixExt1 = 212; //Field offset: 0x0
	public const byte FixExt2 = 213; //Field offset: 0x0
	public const byte FixExt4 = 214; //Field offset: 0x0
	public const byte FixExt8 = 215; //Field offset: 0x0
	public const byte UInt64 = 207; //Field offset: 0x0
	public const byte FixExt16 = 216; //Field offset: 0x0
	public const byte Str16 = 218; //Field offset: 0x0
	public const byte Str32 = 219; //Field offset: 0x0
	public const byte Array16 = 220; //Field offset: 0x0
	public const byte Array32 = 221; //Field offset: 0x0
	public const byte Map16 = 222; //Field offset: 0x0
	public const byte Map32 = 223; //Field offset: 0x0
	public const byte MinNegativeFixInt = 224; //Field offset: 0x0
	public const byte MaxNegativeFixInt = 255; //Field offset: 0x0
	public const byte Str8 = 217; //Field offset: 0x0
	public const byte UInt32 = 206; //Field offset: 0x0
	public const byte UInt16 = 205; //Field offset: 0x0
	public const byte UInt8 = 204; //Field offset: 0x0
	public const byte MaxFixInt = 127; //Field offset: 0x0
	public const byte MinFixMap = 128; //Field offset: 0x0
	public const byte MaxFixMap = 143; //Field offset: 0x0
	public const byte MinFixArray = 144; //Field offset: 0x0
	public const byte MaxFixArray = 159; //Field offset: 0x0
	public const byte MinFixStr = 160; //Field offset: 0x0
	public const byte MaxFixStr = 191; //Field offset: 0x0
	public const byte Nil = 192; //Field offset: 0x0
	public const byte NeverUsed = 193; //Field offset: 0x0
	public const byte False = 194; //Field offset: 0x0
	public const byte True = 195; //Field offset: 0x0
	public const byte Bin8 = 196; //Field offset: 0x0
	public const byte Bin16 = 197; //Field offset: 0x0
	public const byte Bin32 = 198; //Field offset: 0x0
	public const byte Ext8 = 199; //Field offset: 0x0
	public const byte Ext16 = 200; //Field offset: 0x0
	public const byte Ext32 = 201; //Field offset: 0x0
	public const byte Float32 = 202; //Field offset: 0x0
	public const byte Float64 = 203; //Field offset: 0x0
	private static readonly MessagePackType[] typeLookupTable; //Field offset: 0x0
	private static readonly String[] formatNameTable; //Field offset: 0x8

	private static MessagePackCode() { }

	public static string ToFormatName(byte code) { }

	public static MessagePackType ToMessagePackType(byte code) { }

}

