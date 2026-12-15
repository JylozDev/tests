namespace Models.Physics.StaticShapes.Data;

public struct StaticHullShapeData
{
	public int HullDataId; //Field offset: 0x0
	public Vector3 WorldPosition; //Field offset: 0x4
	public Quaternion WorldOrientation; //Field offset: 0x10
	public byte SurfaceType; //Field offset: 0x20
	public int HitType; //Field offset: 0x24
	public float Restitution; //Field offset: 0x28
	public float Friction; //Field offset: 0x2C

}

