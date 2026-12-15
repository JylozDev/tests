namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct UnityMaterialObjectLink
{
	[Key(0)]
	public UnityObjectLink materialObjectLink; //Field offset: 0x0

	public void Deserialize(out Material materialObject) { }

	public void Serialize(Material materialObject) { }

}

