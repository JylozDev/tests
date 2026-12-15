namespace Tripolygon.UModelerX.Runtime;

public static class TexturePaintFontResolver
{
	private static readonly Dictionary<String, Font> fontLoadCache; //Field offset: 0x0
	public static Func<String, Font> EditorFontLoader; //Field offset: 0x8

	private static TexturePaintFontResolver() { }

	public static Font LoadFont(string fontIdentifier) { }

	private static Font LoadFontWithoutCache(string fontIdentifier) { }

}

