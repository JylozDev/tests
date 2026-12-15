namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureTexturePaintBitmap
{
	public string channel; //Field offset: 0x10
	public Byte[] bitmap_image; //Field offset: 0x18

	public DataStructureTexturePaintBitmap() { }

	internal void Deserialize(TexturePaintBitmap textureBakeData) { }

}

