namespace Utils.CustomLoggers;

[Extension]
public static class LogUtils
{

	[Extension]
	public static TResult AndReturn(Exception _, TResult value) { }

	[Extension]
	public static string Truncate(string stringToCrop, int minLength = 4, int length = 8) { }

}

