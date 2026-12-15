namespace Tripolygon.UModelerX.Runtime;

public struct EdBuildVersion
{
	public string ModifierGUID; //Field offset: 0x0
	public int PosVersion; //Field offset: 0x8
	public int ColorVersion; //Field offset: 0xC
	public int UVVersion; //Field offset: 0x10
	public int BoneWeightVersion; //Field offset: 0x14
	public int IndexVersion; //Field offset: 0x18
	public bool OptimizedTopology; //Field offset: 0x1C
	public int TransformVersion; //Field offset: 0x20

	public EdBuildVersion(string ModifierGUID, int StartVersion) { }

	public EdBuildVersion(EdBuildVersion sourceVersion) { }

	public EdBuildVersion(string version) { }

	public bool BuildCheck(EdBuildVersion newVersion, ref EdBuildHint hint) { }

	public virtual bool Equals(object obj) { }

	public void FromString(string version) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(EdBuildVersion a, EdBuildVersion b) { }

	public static bool op_Inequality(EdBuildVersion a, EdBuildVersion b) { }

	public EdBuildVersion RefreshVersion(EdBuildHint hint) { }

	public EdBuildVersion ResetVersion(EdBuildHint hint) { }

	public virtual string ToString() { }

	public void UpdateVersionPartial(EdBuildVersion updateVersion, EdBuildHint partial) { }

}

