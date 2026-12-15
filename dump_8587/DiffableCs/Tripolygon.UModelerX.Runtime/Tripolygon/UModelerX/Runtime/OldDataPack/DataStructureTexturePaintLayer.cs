namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureTexturePaintLayer
{
	internal enum Type : int
	{
		Paint = 0,
		Fill = 1,
		Group = 2,
		Sticker = 3,
		Decal = 3,
		Normal = 0,
	}

	public int id; //Field offset: 0x10
	public Type type; //Field offset: 0x14
	public BlendType blendType; //Field offset: 0x18
	public string name; //Field offset: 0x20
	public int opacity; //Field offset: 0x28
	public bool visible; //Field offset: 0x2C
	public int group; //Field offset: 0x30
	public List<DataStructureTexturePaintProperty> texturePaintProperty; //Field offset: 0x38
	public Vector2 tiling; //Field offset: 0x40
	public Vector2 offset; //Field offset: 0x48
	public Vector3 decalNormal; //Field offset: 0x50
	public Vector3 decalSize; //Field offset: 0x5C
	public float decalrotation; //Field offset: 0x68
	public Vector3 decalPosition; //Field offset: 0x6C
	public Vector3 cameraPosition; //Field offset: 0x78
	public float decalSizeAspectRatio; //Field offset: 0x84
	public bool isMaskSelected; //Field offset: 0x88
	public Vector2[] wrapOffset; //Field offset: 0x90
	public List<DataStructureTexturePaintBitmap> bitmap; //Field offset: 0x98
	public float rotation; //Field offset: 0xA0

	public DataStructureTexturePaintLayer() { }

	internal void Deserialize(TexturePaintLayer texturePaintLayer) { }

}

