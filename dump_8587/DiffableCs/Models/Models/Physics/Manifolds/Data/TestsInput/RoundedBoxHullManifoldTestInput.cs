namespace Models.Physics.Manifolds.Data.TestsInput;

public struct RoundedBoxHullManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public Vector3 Size1; //Field offset: 0x1C
	public float RoundRadius1; //Field offset: 0x28
	public byte SurfaceType1; //Field offset: 0x2C
	public Vector3 Position2; //Field offset: 0x30
	public Quaternion Orientation2; //Field offset: 0x3C
	public HullDataPointer Hull2; //Field offset: 0x50
	public byte SurfaceType2; //Field offset: 0x60

}

