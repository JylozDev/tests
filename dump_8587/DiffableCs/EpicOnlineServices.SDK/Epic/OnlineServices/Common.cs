namespace Epic.OnlineServices;

public sealed class Common
{
	public const int EPICACCOUNTID_MAX_LENGTH = 32; //Field offset: 0x0
	public const ulong INVALID_NOTIFICATIONID = 0; //Field offset: 0x0
	public static readonly Utf8String IPT_UNKNOWN; //Field offset: 0x0
	public const int OPT_EPIC = 100; //Field offset: 0x0
	public const int OPT_UNKNOWN = 0; //Field offset: 0x0
	public const int PRODUCTUSERID_MAX_LENGTH = 32; //Field offset: 0x0
	public const int WINDOWS_STEAM_OPT = 4000; //Field offset: 0x0

	public Common() { }

	public static bool IsOperationComplete(Result result) { }

	public static Result ToString(ArraySegment<Byte> byteArray, out Utf8String outBuffer) { }

	public static Utf8String ToString(ArraySegment<Byte> byteArray) { }

	public static Utf8String ToString(Result result) { }

}

