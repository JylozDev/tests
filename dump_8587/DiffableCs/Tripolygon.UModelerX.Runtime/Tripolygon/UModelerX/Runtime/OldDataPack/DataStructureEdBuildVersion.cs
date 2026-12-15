namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureEdBuildVersion
{
	public string ModifierGUID; //Field offset: 0x10
	public int PosVersion; //Field offset: 0x18
	public int ColorVersion; //Field offset: 0x1C
	public int UVVersion; //Field offset: 0x20
	public int NormalVersion; //Field offset: 0x24
	public int IndexVersion; //Field offset: 0x28
	public int BoneWeightVersion; //Field offset: 0x2C

	public DataStructureEdBuildVersion() { }

	public void Deserialize(ref EdBuildVersion destVersion) { }

}

