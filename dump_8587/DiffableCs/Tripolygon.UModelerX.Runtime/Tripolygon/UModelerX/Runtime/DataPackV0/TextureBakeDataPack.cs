namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct TextureBakeDataPack : UMXDataPackSerializer<TextureBakeData>
{
	[Key(0)]
	public string name; //Field offset: 0x0
	[Key(1)]
	public ChannelFormat channelFormat; //Field offset: 0x8
	[Key(2)]
	public Byte[] bitmapImage; //Field offset: 0x10

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TextureBakeData>.Deserialize(out TextureBakeData textureBakeData) { }

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TextureBakeData>.Serialize(TextureBakeData textureBakeData) { }

}

