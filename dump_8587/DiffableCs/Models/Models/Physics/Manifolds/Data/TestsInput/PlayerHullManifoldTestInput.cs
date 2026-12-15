namespace Models.Physics.Manifolds.Data.TestsInput;

public struct PlayerHullManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public float Length1; //Field offset: 0xC
	public float Radius1; //Field offset: 0x10
	public byte SurfaceType1; //Field offset: 0x14
	public Vector3 Position2; //Field offset: 0x18
	public Quaternion Orientation2; //Field offset: 0x24
	public HullDataPointer Hull2; //Field offset: 0x38
	public byte SurfaceType2; //Field offset: 0x48

}

