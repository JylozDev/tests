namespace Epic.OnlineServices;

[Extension]
public static class Extensions
{

	[Extension]
	public static bool IsOperationComplete(Result result) { }

	[Extension]
	public static Utf8String ToHexString(Byte[] byteArray) { }

	[Extension]
	public static Utf8String ToHexString(ArraySegment<Byte> arraySegment) { }

}

