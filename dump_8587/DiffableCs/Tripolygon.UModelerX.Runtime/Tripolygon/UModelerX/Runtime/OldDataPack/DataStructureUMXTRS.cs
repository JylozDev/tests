namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public struct DataStructureUMXTRS
{
	[SerializeField]
	public Vector3 position; //Field offset: 0x0
	[SerializeField]
	public Quaternion rotation; //Field offset: 0xC
	[SerializeField]
	public Vector3 scale; //Field offset: 0x1C

	internal void Deserialize(ref UMXTRS uMXTRS) { }

}

