namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct UnityTextureObjectLink
{
	[Key(0)]
	public UnityObjectLink materialObjectLink; //Field offset: 0x0

	public void Deserialize(out Texture textureObject) { }

	public void Serialize(Texture textureObject) { }

}

