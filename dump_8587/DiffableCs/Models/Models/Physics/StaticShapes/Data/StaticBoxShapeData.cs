namespace Models.Physics.StaticShapes.Data;

public struct StaticBoxShapeData
{
	public float Width; //Field offset: 0x0
	public float Height; //Field offset: 0x4
	public float Length; //Field offset: 0x8
	public byte SurfaceType; //Field offset: 0xC
	public int HitType; //Field offset: 0x10
	public float Restitution; //Field offset: 0x14
	public float Friction; //Field offset: 0x18
	public Vector3 WorldPosition; //Field offset: 0x1C
	public Quaternion WorldOrientation; //Field offset: 0x28

}

