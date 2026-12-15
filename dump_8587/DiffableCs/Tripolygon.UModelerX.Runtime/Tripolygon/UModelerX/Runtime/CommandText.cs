namespace Tripolygon.UModelerX.Runtime;

public class CommandText : HistoryCommand
{
	private static Material _fontRenderMaterial; //Field offset: 0x0
	public string text; //Field offset: 0x20
	public Vector4 boxRect; //Field offset: 0x28
	public string fontName; //Field offset: 0x38
	public int fontSize; //Field offset: 0x40
	public int fontStyle; //Field offset: 0x44
	public int alignment; //Field offset: 0x48
	public Color textColor; //Field offset: 0x4C

	public CommandText() { }

	public CommandText(int layerid, string channel, string text, Vector4 boxRect, string fontName, int fontSize, int fontStyle, int alignment, Color textColor) { }

	private static TextGenerationSettings BuildTextGenerationSettings(Font font, int fontSize, FontStyle fontStyle, TextAnchor alignment, float boxW, float boxH) { }

	public static TextGenerator CreateTextLayout(Font font, string text, int fontSize, FontStyle fontStyle, TextAnchor alignment, float boxW, float boxH) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData data, RenderTexture target) { }

	private static Material GetFontRenderMaterial() { }

	private Font LoadFont() { }

	public static void RenderTextToRT(RenderTexture target, string text, Vector4 boxRect, Font font, int fontSize, FontStyle fontStyle, TextAnchor alignment, Color textColor) { }

}

