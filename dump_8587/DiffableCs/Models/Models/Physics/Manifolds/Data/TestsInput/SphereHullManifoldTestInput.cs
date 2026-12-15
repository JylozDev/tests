namespace Models.Physics.Manifolds.Data.TestsInput;

public struct SphereHullManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public float Radius1; //Field offset: 0xC
	public byte SurfaceType1; //Field offset: 0x10
	public Vector3 Position2; //Field offset: 0x14
	public Quaternion Orientation2; //Field offset: 0x20
	public HullDataPointer Hull2; //Field offset: 0x30
	public byte SurfaceType2; //Field offset: 0x40

}

