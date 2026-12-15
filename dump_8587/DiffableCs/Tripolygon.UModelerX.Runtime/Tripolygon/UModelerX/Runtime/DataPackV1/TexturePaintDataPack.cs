namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintDataPack
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public List<Int32> layerOrderSort; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal int <Deserialize>b__0(TexturePaintLayer a, TexturePaintLayer b) { }

	}

	[Key(0)]
	public int materialIndex; //Field offset: 0x0
	[Key(1)]
	public UnityMaterialObjectLink paintDataMaterial; //Field offset: 0x8
	[Key(2)]
	public int resolution; //Field offset: 0x20
	[Key(3)]
	public int selectedChannelIndex; //Field offset: 0x24
	[Key(4)]
	public TexturePaintChannelDataPack[] textureChannel; //Field offset: 0x28
	[Key(5)]
	public TextureBakeDataPack[] textureBakeData; //Field offset: 0x30
	[Key(6)]
	public TexturePaintOutputDataPack[] textureOutputData; //Field offset: 0x38
	[Key(7)]
	public TexturePaintLayerDataPack[] textureLayerData; //Field offset: 0x40
	[Key(8)]
	public Int32[] layerOrder; //Field offset: 0x48

	internal void Deserialize(out TexturePaintData texturePaintData) { }

	internal void Serialize(TexturePaintData texturePaintData) { }

}

