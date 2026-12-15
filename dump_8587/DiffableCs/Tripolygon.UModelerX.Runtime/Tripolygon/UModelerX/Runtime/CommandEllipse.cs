namespace Tripolygon.UModelerX.Runtime;

public class CommandEllipse : HistoryCommand
{
	public Vector4 shapeRect; //Field offset: 0x20
	public float strokeWidth; //Field offset: 0x30
	public Color strokeColor; //Field offset: 0x34
	public Color fillColor; //Field offset: 0x44
	public int strokeStyle; //Field offset: 0x54
	public float dashLen; //Field offset: 0x58
	public float gapLen; //Field offset: 0x5C
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x60

	public CommandEllipse() { }

	public CommandEllipse(int layerid, string channel, Vector4 shapeRect, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, SelectionSnapshot selectionBefore = null) { }

	private static void ApplySelectionMask(RenderTexture source, RenderTexture target, RenderTexture mask, Vector2 maskOffset) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData data, RenderTexture target) { }

	private RenderTexture GetSelectionMask(TexturePaintData data) { }

}

