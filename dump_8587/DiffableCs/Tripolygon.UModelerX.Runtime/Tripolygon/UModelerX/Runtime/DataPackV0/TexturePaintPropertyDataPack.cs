namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct TexturePaintPropertyDataPack
{
	[Key(0)]
	public string channel; //Field offset: 0x0
	[Key(1)]
	public bool active; //Field offset: 0x8
	[Key(2)]
	public Color32 color; //Field offset: 0x9
	[Key(3)]
	public float value; //Field offset: 0x10
	[Key(4)]
	public UnityTextureObjectLink fillTexture; //Field offset: 0x18

	internal void Deserialize(TexturePaintProperty texturePaintPorperty) { }

	internal void Serialize(TexturePaintProperty texturePaintPorperty) { }

}

