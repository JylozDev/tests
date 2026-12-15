namespace Models.Physics.Manifolds.Data.TestsInput;

public struct BoxTerrainManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public Quaternion Orientation1; //Field offset: 0xC
	public Vector3 Size1; //Field offset: 0x1C
	public byte SurfaceType1; //Field offset: 0x28
	public Vector3 TerrainPosition; //Field offset: 0x2C
	public float TerrainSizeX; //Field offset: 0x38
	public float TerrainSizeZ; //Field offset: 0x3C
	public int TerrainVerticesCountX; //Field offset: 0x40
	public int TerrainVerticesCountZ; //Field offset: 0x44
	public Single[] TerrainHeightData; //Field offset: 0x48
	public Byte[] TerrainSurfaceTypeData; //Field offset: 0x50

}

