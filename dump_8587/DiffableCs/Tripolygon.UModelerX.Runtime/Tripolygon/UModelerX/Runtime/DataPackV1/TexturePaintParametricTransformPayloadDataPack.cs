namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintParametricTransformPayloadDataPack
{
	[Key(0)]
	public Matrix4x4DataPack contentToWorld; //Field offset: 0x0
	[Key(1)]
	public Vector2[] quadCorners; //Field offset: 0x40
	[Key(2)]
	public string channel; //Field offset: 0x48

	public void ApplyTo(TexturePaintLayer layer) { }

	public void CopyFrom(TexturePaintLayer layer) { }

}

