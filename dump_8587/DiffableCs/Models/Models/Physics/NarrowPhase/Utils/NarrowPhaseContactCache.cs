namespace Models.Physics.NarrowPhase.Utils;

public struct NarrowPhaseContactCache
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public Vector3 Position2; //Field offset: 0x1C
	public Quaternion Orientation2; //Field offset: 0x28
	public bool HasContact; //Field offset: 0x38
	public int FeatureCode; //Field offset: 0x3C

}

