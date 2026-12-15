namespace Tripolygon.UModelerX.Runtime;

public class CommandLine : HistoryCommand
{
	public Vector2 lineStart; //Field offset: 0x20
	public Vector2 lineEnd; //Field offset: 0x28
	public float strokeWidth; //Field offset: 0x30
	public Color strokeColor; //Field offset: 0x34
	public int strokeStyle; //Field offset: 0x44
	public float dashLen; //Field offset: 0x48
	public float gapLen; //Field offset: 0x4C
	public int lineCap; //Field offset: 0x50
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x58

	public CommandLine() { }

	public CommandLine(int layerid, string channel, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, int lineCap, SelectionSnapshot selectionBefore = null) { }

	private static void ApplySelectionMask(RenderTexture source, RenderTexture target, RenderTexture mask, Vector2 maskOffset) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData data, RenderTexture target) { }

	private RenderTexture GetSelectionMask(TexturePaintData data) { }

}

