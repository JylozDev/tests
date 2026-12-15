namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintLayerDataPack : UMXDataPackSerializer<TexturePaintLayer>
{
	internal enum Type : int
	{
		Paint = 0,
		Fill = 1,
		Group = 2,
		Sticker = 3,
		Text = 4,
		Shape = 5,
		Decal = 3,
		Normal = 0,
	}

	[Key(0)]
	public int id; //Field offset: 0x0
	[Key(1)]
	public Type type; //Field offset: 0x4
	[Key(2)]
	public BlendType blendType; //Field offset: 0x8
	[Key(3)]
	public string name; //Field offset: 0x10
	[Key(4)]
	public int opacity; //Field offset: 0x18
	[Key(5)]
	public bool visible; //Field offset: 0x1C
	[Key(6)]
	public int group; //Field offset: 0x20
	[Key(7)]
	public TexturePaintPropertyDataPack[] texturePaintProperty; //Field offset: 0x28
	[Key(8)]
	public Vector2 tiling; //Field offset: 0x30
	[Key(9)]
	public Vector2 offset; //Field offset: 0x38
	[Key(10)]
	public Vector3 decalNormal; //Field offset: 0x40
	[Key(11)]
	public Vector3 decalSize; //Field offset: 0x4C
	[Key(12)]
	public float decalrotation; //Field offset: 0x58
	[Key(13)]
	public Vector3 decalPosition; //Field offset: 0x5C
	[Key(14)]
	public Vector3 cameraPosition; //Field offset: 0x68
	[Key(15)]
	public float decalSizeAspectRatio; //Field offset: 0x74
	[Key(16)]
	public bool isMaskSelected; //Field offset: 0x78
	[Key(17)]
	public Vector2[] wrapOffset; //Field offset: 0x80
	[Key(18)]
	public TexturePaintBitmapDataPack[] bitmap; //Field offset: 0x88
	[Key(19)]
	public float rotation; //Field offset: 0x90
	[Key(20)]
	public TexturePaintTextPayloadDataPack textPayload; //Field offset: 0x98
	[Key(21)]
	public TexturePaintShapePayloadDataPack shapePayload; //Field offset: 0xD8
	[Key(22)]
	public TexturePaintParametricTransformPayloadDataPack parametricPayload; //Field offset: 0x120

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TexturePaintLayer>.Deserialize(out TexturePaintLayer texturePaintLayer) { }

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TexturePaintLayer>.Serialize(TexturePaintLayer texturePaintLayer) { }

}

