namespace Utils.InstancedRendering.Indirect;

public struct InstancedIndirectPackedMatrix
{
	public float C0X; //Field offset: 0x0
	public float C0Y; //Field offset: 0x4
	public float C0Z; //Field offset: 0x8
	public float C1X; //Field offset: 0xC
	public float C1Y; //Field offset: 0x10
	public float C1Z; //Field offset: 0x14
	public float C2X; //Field offset: 0x18
	public float C2Y; //Field offset: 0x1C
	public float C2Z; //Field offset: 0x20
	public float C3X; //Field offset: 0x24
	public float C3Y; //Field offset: 0x28
	public float C3Z; //Field offset: 0x2C

	public InstancedIndirectPackedMatrix(Matrix4x4 m) { }

}

