namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(False)]
public struct UModelerXHotspotObjectLink
{
	[Key(0)]
	public UnityObjectLink hotspotObjectLink; //Field offset: 0x0

	public void Deserialize(out UModelerXHotspot materialObject) { }

	public void Serialize(UModelerXHotspot materialObject) { }

}

