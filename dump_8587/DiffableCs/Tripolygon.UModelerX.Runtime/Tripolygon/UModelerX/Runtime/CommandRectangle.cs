namespace Tripolygon.UModelerX.Runtime;

public class CommandRectangle : HistoryCommand
{
	public Vector4 shapeRect; //Field offset: 0x20
	public float cornerRadius; //Field offset: 0x30
	public float strokeWidth; //Field offset: 0x34
	public Color strokeColor; //Field offset: 0x38
	public Color fillColor; //Field offset: 0x48
	public int strokeStyle; //Field offset: 0x58
	public float dashLen; //Field offset: 0x5C
	public float gapLen; //Field offset: 0x60
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x68

	public CommandRectangle() { }

	public CommandRectangle(int layerid, string channel, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, SelectionSnapshot selectionBefore = null) { }

	private static void ApplySelectionMask(RenderTexture source, RenderTexture target, RenderTexture mask, Vector2 maskOffset) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData data, RenderTexture target) { }

	private RenderTexture GetSelectionMask(TexturePaintData data) { }

}

