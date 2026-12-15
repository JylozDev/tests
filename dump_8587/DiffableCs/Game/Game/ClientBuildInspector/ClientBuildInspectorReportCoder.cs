namespace Game.ClientBuildInspector;

public static class ClientBuildInspectorReportCoder
{
	public const int AesKeySize = 32; //Field offset: 0x0
	public const int HmacKeySize = 32; //Field offset: 0x0
	public const int IvSize = 16; //Field offset: 0x0
	public const int HmacSize = 32; //Field offset: 0x0
	public static readonly Byte[] Magic; //Field offset: 0x0

	private static ClientBuildInspectorReportCoder() { }

	public static Byte[] ComputeHmac(Byte[] keys, Byte[] data, int length) { }

	public static Aes CreateAes(Byte[] keys) { }

	public static Byte[] Encrypt(Byte[] data, string publicKeyXml) { }

	private static Byte[] SubArray(Byte[] source, int offset, int length) { }

}

