namespace Models.HitBox.Data.Shapes;

public struct HitBoxCapsuleShape
{
	public Vector3 Position; //Field offset: 0x0
	public Vector3 Up; //Field offset: 0xC
	public float Radius; //Field offset: 0x18
	public float Length; //Field offset: 0x1C
	public float MinX; //Field offset: 0x20
	public float MinY; //Field offset: 0x24
	public float MinZ; //Field offset: 0x28
	public float MaxX; //Field offset: 0x2C
	public float MaxY; //Field offset: 0x30
	public float MaxZ; //Field offset: 0x34

}

