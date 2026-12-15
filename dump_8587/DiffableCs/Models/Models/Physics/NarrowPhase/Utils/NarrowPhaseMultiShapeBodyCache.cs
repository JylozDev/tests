namespace Models.Physics.NarrowPhase.Utils;

public struct NarrowPhaseMultiShapeBodyCache
{
	public ShapeType ShapeType; //Field offset: 0x0
	public int ShapeId; //Field offset: 0x4
	public Vector3 ShapePosition; //Field offset: 0x8
	public Quaternion ShapeOrientation; //Field offset: 0x14
	public AABB AABB; //Field offset: 0x24

}

