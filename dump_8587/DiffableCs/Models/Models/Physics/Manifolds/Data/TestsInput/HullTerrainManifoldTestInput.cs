namespace Models.Physics.Manifolds.Data.TestsInput;

public struct HullTerrainManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public HullDataPointer Hull1; //Field offset: 0x20
	public byte SurfaceType1; //Field offset: 0x30
	public Vector3 TerrainPosition; //Field offset: 0x34
	public float TerrainSizeX; //Field offset: 0x40
	public float TerrainSizeZ; //Field offset: 0x44
	public int TerrainVerticesCountX; //Field offset: 0x48
	public int TerrainVerticesCountZ; //Field offset: 0x4C
	public Single[] TerrainHeightData; //Field offset: 0x50
	public Byte[] TerrainSurfaceTypeData; //Field offset: 0x58
	public Single[] TerrainEdgeAnglesData; //Field offset: 0x60

}

