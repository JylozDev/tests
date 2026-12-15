namespace Models.Physics.Manifolds.Data.TestsInput;

public struct CapsuleHullManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public float Length1; //Field offset: 0x1C
	public float Radius1; //Field offset: 0x20
	public byte SurfaceType1; //Field offset: 0x24
	public Vector3 Position2; //Field offset: 0x28
	public Quaternion Orientation2; //Field offset: 0x34
	public HullDataPointer Hull2; //Field offset: 0x48
	public byte SurfaceType2; //Field offset: 0x58

}

