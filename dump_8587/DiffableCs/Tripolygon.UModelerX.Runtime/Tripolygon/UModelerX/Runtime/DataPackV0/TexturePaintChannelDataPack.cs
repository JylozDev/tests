namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct TexturePaintChannelDataPack : UMXDataPackSerializer<TexturePaintChannel>
{
	internal enum PixelFormat : int
	{
		RGB24 = 0,
		RGBA32 = 1,
		R8 = 2,
	}

	[Key(0)]
	public string name; //Field offset: 0x0
	[Key(1)]
	public ChannelFormat channelFormat; //Field offset: 0x8
	[Key(2)]
	public string shaderval; //Field offset: 0x10
	[Key(3)]
	public ChannelMask channelmask; //Field offset: 0x18
	[Key(4)]
	public Color32 backgroundColor; //Field offset: 0x1C

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TexturePaintChannel>.Deserialize(out TexturePaintChannel texturePaintChannel) { }

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TexturePaintChannel>.Serialize(TexturePaintChannel texturePaintChannel) { }

}

