namespace Models.Physics.Manifolds.Data.TestsInput;

public struct HullHullManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public HullDataPointer Hull1; //Field offset: 0x20
	public byte SurfaceType1; //Field offset: 0x30
	public Vector3 Position2; //Field offset: 0x34
	public Quaternion Orientation2; //Field offset: 0x40
	public HullDataPointer Hull2; //Field offset: 0x50
	public byte SurfaceType2; //Field offset: 0x60
	public int ContactCachePrevIndex; //Field offset: 0x64
	public int ContactCacheIndex; //Field offset: 0x68

}

