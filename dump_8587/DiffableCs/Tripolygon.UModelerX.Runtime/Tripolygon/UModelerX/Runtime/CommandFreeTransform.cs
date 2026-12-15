namespace Tripolygon.UModelerX.Runtime;

public class CommandFreeTransform : SelectionHistoryCommand
{
	public Vector2 scale; //Field offset: 0x28
	public float rotation; //Field offset: 0x30
	public Vector2 anchorUV; //Field offset: 0x34
	public Vector2 centerUV; //Field offset: 0x3C
	public Vector2 shear; //Field offset: 0x44
	public Vector2[] cornerOffsetsUV; //Field offset: 0x50
	public Rect obbBoundsForDistort; //Field offset: 0x58
	public Vector2[] srcQuadCornersUV; //Field offset: 0x68
	public Vector2[] newQuadCorners; //Field offset: 0x70

	public CommandFreeTransform() { }

	public CommandFreeTransform(int layerid, string channel, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, SelectionSnapshot beforeState) { }

	public CommandFreeTransform(int layerid, string channel, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, SelectionSnapshot beforeState) { }

	public CommandFreeTransform(int layerid, string channel, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV, Vector2[] newQuadCorners, SelectionSnapshot beforeState) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

	private void RefreshLayerAfterExecute(TexturePaintData texturePaintData) { }

}

