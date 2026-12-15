namespace Models.HitBox.Data.Shapes;

public struct HitBoxBoxShape
{
	public Vector3 Position; //Field offset: 0x0
	public Quaternion Orientation; //Field offset: 0xC
	public float Width; //Field offset: 0x1C
	public float Height; //Field offset: 0x20
	public float Length; //Field offset: 0x24
	public float MinX; //Field offset: 0x28
	public float MinY; //Field offset: 0x2C
	public float MinZ; //Field offset: 0x30
	public float MaxX; //Field offset: 0x34
	public float MaxY; //Field offset: 0x38
	public float MaxZ; //Field offset: 0x3C

}

