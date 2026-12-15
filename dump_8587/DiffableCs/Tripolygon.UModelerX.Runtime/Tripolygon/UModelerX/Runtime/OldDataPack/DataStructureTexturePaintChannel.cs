namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureTexturePaintChannel
{
	internal enum PixelFormat : int
	{
		RGB24 = 0,
		RGBA32 = 1,
		R8 = 2,
	}

	public string name; //Field offset: 0x10
	public ChannelFormat channelFormat; //Field offset: 0x18
	public string shaderval; //Field offset: 0x20
	public ChannelMask channelmask; //Field offset: 0x28
	public Texture png; //Field offset: 0x30

	public DataStructureTexturePaintChannel() { }

	public void Deserialize(out TexturePaintChannel texturePaintChannel) { }

}

