namespace Tripolygon.UModeler.UI;

[Extension]
public static class IApplicationCacheExtensions
{

	[Extension]
	public static object Pop(IApplicationCache applicationCache, string key, object defaultValue) { }

	[Extension]
	public static void SetValue(IApplicationCache applicationCache, string key, object value) { }

	[Extension]
	public static void SetVolatileValue(IApplicationCache applicationCache, string key, object value) { }

}

