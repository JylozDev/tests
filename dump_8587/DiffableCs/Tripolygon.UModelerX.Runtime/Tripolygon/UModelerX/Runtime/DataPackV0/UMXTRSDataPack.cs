namespace Tripolygon.UModelerX.Runtime.DataPackV0;

[MessagePackObject(False)]
public struct UMXTRSDataPack
{
	[Key(0)]
	public Vector3 position; //Field offset: 0x0
	[Key(1)]
	public Quaternion rotation; //Field offset: 0xC
	[Key(2)]
	public Vector3 scale; //Field offset: 0x1C

	public void Deserialize(ref UMXTRS umxTRSData) { }

	public void Serialize(UMXTRS umxTRSData) { }

}

