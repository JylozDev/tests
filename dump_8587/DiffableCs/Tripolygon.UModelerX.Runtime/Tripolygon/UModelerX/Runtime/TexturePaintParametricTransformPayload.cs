namespace Tripolygon.UModelerX.Runtime;

public class TexturePaintParametricTransformPayload
{
	public Matrix4x4 contentToWorld; //Field offset: 0x10
	public Vector2[] quadCorners; //Field offset: 0x50
	public string channel; //Field offset: 0x58

	public TexturePaintParametricTransformPayload() { }

	public TexturePaintParametricTransformPayload Clone() { }

}

