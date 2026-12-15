namespace UI.Ping;

[Extension]
public static class PingExtensions
{
	private static readonly StringBuilder _stringBuilder; //Field offset: 0x0

	private static PingExtensions() { }

	[Extension]
	public static Ping AsPing(int amount) { }

	[Extension]
	public static string ToColoredString(Ping ping, PingViewDescriptions pingViewDescriptions) { }

}

