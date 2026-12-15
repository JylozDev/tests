namespace Epic.OnlineServices.Version;

public sealed class VersionInterface
{
	public static readonly Utf8String COMPANY_NAME; //Field offset: 0x0
	public const int HOTFIX = 3; //Field offset: 0x0
	public const int MAJOR = 1; //Field offset: 0x0
	public const int MINOR = 20; //Field offset: 0x0
	public const int PATCH = 0; //Field offset: 0x0
	public static readonly Utf8String COPYRIGHT_STRING; //Field offset: 0x8
	public static readonly Utf8String PRODUCT_IDENTIFIER; //Field offset: 0x10
	public static readonly Utf8String PRODUCT_NAME; //Field offset: 0x18

	private static VersionInterface() { }

	public VersionInterface() { }

	public static Utf8String GetVersion() { }

}

