namespace Models.Physics.StaticShapes.Data;

public struct StaticTriangleShapeData
{
	public Vector3 WorldPositionA; //Field offset: 0x0
	public Vector3 WorldPositionB; //Field offset: 0xC
	public Vector3 WorldPositionC; //Field offset: 0x18
	public byte SurfaceType; //Field offset: 0x24
	public int HitType; //Field offset: 0x28
	public float Restitution; //Field offset: 0x2C
	public float Friction; //Field offset: 0x30

}

