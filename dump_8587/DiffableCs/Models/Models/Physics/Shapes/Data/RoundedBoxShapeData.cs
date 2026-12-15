namespace Models.Physics.Shapes.Data;

public struct RoundedBoxShapeData
{
	public float Width; //Field offset: 0x0
	public float Height; //Field offset: 0x4
	public float Length; //Field offset: 0x8
	public float RoundRadius; //Field offset: 0xC
	public byte SurfaceType; //Field offset: 0x10
	public int HitType; //Field offset: 0x14
	public float Restitution; //Field offset: 0x18
	public float Friction; //Field offset: 0x1C

}

