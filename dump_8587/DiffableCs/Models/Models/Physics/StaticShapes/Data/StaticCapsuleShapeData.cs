namespace Models.Physics.StaticShapes.Data;

public struct StaticCapsuleShapeData
{
	public float Length; //Field offset: 0x0
	public float Radius; //Field offset: 0x4
	public byte SurfaceType; //Field offset: 0x8
	public int HitType; //Field offset: 0xC
	public float Restitution; //Field offset: 0x10
	public float Friction; //Field offset: 0x14
	public Vector3 WorldPosition; //Field offset: 0x18
	public Quaternion WorldOrientation; //Field offset: 0x24
	public Vector3 Up; //Field offset: 0x34

}

