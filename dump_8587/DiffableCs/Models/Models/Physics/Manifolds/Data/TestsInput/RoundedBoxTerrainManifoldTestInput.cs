namespace Models.Physics.Manifolds.Data.TestsInput;

public struct RoundedBoxTerrainManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public Vector3 Size1; //Field offset: 0x1C
	public float RoundRadius1; //Field offset: 0x28
	public byte SurfaceType1; //Field offset: 0x2C
	public Vector3 TerrainPosition; //Field offset: 0x30
	public float TerrainSizeX; //Field offset: 0x3C
	public float TerrainSizeZ; //Field offset: 0x40
	public int TerrainVerticesCountX; //Field offset: 0x44
	public int TerrainVerticesCountZ; //Field offset: 0x48
	public Single[] TerrainHeightData; //Field offset: 0x50
	public Byte[] TerrainSurfaceTypeData; //Field offset: 0x58

}

