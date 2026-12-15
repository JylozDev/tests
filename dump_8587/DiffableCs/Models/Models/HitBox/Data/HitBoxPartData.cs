namespace Models.HitBox.Data;

public struct HitBoxPartData
{
	public int HitType; //Field offset: 0x0
	public byte SurfaceType; //Field offset: 0x4
	public HitBoxShapeType ShapeType; //Field offset: 0x8
	public int ShapeId; //Field offset: 0xC

}

