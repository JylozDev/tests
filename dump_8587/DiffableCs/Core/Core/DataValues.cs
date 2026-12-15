namespace Core;

public static class DataValues
{
	[ThreadStatic]
	private static WriteStreamSerializer _serializer; //Field offset: 0x80000000

	public static IValue ToValue(IData data) { }

}

