namespace Models.Physics.Shapes.Data;

public struct TerrainShapeData
{
	public float SizeX; //Field offset: 0x0
	public float SizeZ; //Field offset: 0x4
	public int VerticesCountX; //Field offset: 0x8
	public int VerticesCountZ; //Field offset: 0xC
	public float Thickness; //Field offset: 0x10
	public Single[] HeightData; //Field offset: 0x18
	public Single[] SpatialTreeData; //Field offset: 0x20
	public Byte[] SurfaceTypeData; //Field offset: 0x28
	public Single[] EdgeAnglesData; //Field offset: 0x30
	public float Restitution; //Field offset: 0x38
	public float Friction; //Field offset: 0x3C
	public Vector3 AABBOffsetMin; //Field offset: 0x40
	public Vector3 AABBOffsetMax; //Field offset: 0x4C
	public Byte[] RuntimeSurfaceTypeData; //Field offset: 0x58

}

