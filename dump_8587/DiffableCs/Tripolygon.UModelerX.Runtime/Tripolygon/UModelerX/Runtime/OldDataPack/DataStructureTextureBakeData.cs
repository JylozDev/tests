namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureTextureBakeData
{
	public string name; //Field offset: 0x10
	public ChannelFormat channelFormat; //Field offset: 0x18
	public Byte[] bitmap_image; //Field offset: 0x20

	public DataStructureTextureBakeData() { }

	internal void Deserialize(TextureBakeData textureBakeData) { }

}

