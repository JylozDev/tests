namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct FFDModifierPropertiesDataPack
{
	[Key(0)]
	public Vector3[] Points; //Field offset: 0x0
	[Key(1)]
	public Vector3 BoundMin; //Field offset: 0x8
	[Key(2)]
	public Vector3 BoundMax; //Field offset: 0x14

	public void Deserialize(FFDModifier ffdModifier) { }

	public void Serialize(Properties properties) { }

}

