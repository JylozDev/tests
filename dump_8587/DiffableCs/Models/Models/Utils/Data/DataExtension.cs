namespace Models.Utils.Data;

[Extension]
public static class DataExtension
{
	private static readonly IWriteBinarySerializer _writeBinarySerializer; //Field offset: 0x0
	private static readonly IReadBinarySerializer _readBinarySerializer; //Field offset: 0x8
	private static readonly IReadBinarySerializer _updateBinarySerializer; //Field offset: 0x10
	private static readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x18

	private static DataExtension() { }

	[Extension]
	public static Byte[] ToBytes(IData data) { }

	[Extension]
	public static bool TryFromBytes(IData data, Byte[] bytes) { }

	[Extension]
	public static bool TryReadDiff(IData data, IBinaryReadStream stream) { }

	[Extension]
	public static bool TryReadWhole(IData data, IBinaryReadStream stream) { }

	[Extension]
	public static bool TryUpdateBytes(IData data, Byte[] bytes) { }

	[Extension]
	public static void Write(IData data, IBinaryWriteStream writeStream) { }

}

