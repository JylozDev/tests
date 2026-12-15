namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct TexturePaintOutputDataPack : UMXDataPackSerializer<TexturePaintOutput>
{
	[Key(0)]
	public string shaderval; //Field offset: 0x0
	[Key(1)]
	public UnityTextureObjectLink outputTexture; //Field offset: 0x8

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TexturePaintOutput>.Deserialize(out TexturePaintOutput texturePaintOutputData) { }

	private override void Tripolygon.UModelerX.Runtime.UMXDataPackSerializer<Tripolygon.UModelerX.Runtime.TexturePaintOutput>.Serialize(TexturePaintOutput texturePaintOutputData) { }

}

