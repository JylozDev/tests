namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintBitmapDataPack
{
	[Key(0)]
	public string channel; //Field offset: 0x0
	[Key(1)]
	public Byte[] bitmapImage; //Field offset: 0x8

	internal void Deserialize(TexturePaintBitmap textureBakeData) { }

	internal void Serialize(TexturePaintBitmap texturePaintBitmapData) { }

}

