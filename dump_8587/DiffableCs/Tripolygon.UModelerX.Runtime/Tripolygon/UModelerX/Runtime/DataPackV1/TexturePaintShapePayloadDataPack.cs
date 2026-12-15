namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintShapePayloadDataPack
{
	[Key(0)]
	public int shapeKind; //Field offset: 0x0
	[Key(1)]
	public Vector2 shapeAnchor; //Field offset: 0x4
	[Key(2)]
	public Vector2 shapeCurrent; //Field offset: 0xC
	[Key(3)]
	public float shapeStrokeWidth; //Field offset: 0x14
	[Key(4)]
	public Vector4 shapeStrokeColor; //Field offset: 0x18
	[Key(5)]
	public Vector4 shapeFillColor; //Field offset: 0x28
	[Key(6)]
	public int shapeStrokeStyle; //Field offset: 0x38
	[Key(7)]
	public float shapeCornerRadius; //Field offset: 0x3C
	[Key(8)]
	public int shapeLineCap; //Field offset: 0x40

	public void ApplyTo(TexturePaintLayer layer) { }

	public void CopyFrom(TexturePaintLayer layer) { }

}

