namespace Tripolygon.UModelerX.Runtime;

public class TexturePaintShapePayload
{
	public ParametricShapeKind shapeKind; //Field offset: 0x10
	public Vector2 shapeAnchor; //Field offset: 0x14
	public Vector2 shapeCurrent; //Field offset: 0x1C
	public float shapeStrokeWidth; //Field offset: 0x24
	public Color shapeStrokeColor; //Field offset: 0x28
	public Color shapeFillColor; //Field offset: 0x38
	public int shapeStrokeStyle; //Field offset: 0x48
	public float shapeCornerRadius; //Field offset: 0x4C
	public int shapeLineCap; //Field offset: 0x50

	public TexturePaintShapePayload() { }

	public TexturePaintShapePayload Clone() { }

}

