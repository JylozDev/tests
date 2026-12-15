namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureTexturePaintProperty
{
	public string channel; //Field offset: 0x10
	public bool active; //Field offset: 0x18
	public Color color; //Field offset: 0x1C
	public float value; //Field offset: 0x2C
	public Texture filltexture; //Field offset: 0x30

	public DataStructureTexturePaintProperty() { }

	internal void Deserialize(TexturePaintProperty texturePaintPorperty) { }

}

