namespace Models.Physics.Manifolds.Data.TestsInput;

public struct PlayerTerrainManifoldTestInput
{
	public Vector3 Position1; //Field offset: 0x0
	public float Length1; //Field offset: 0xC
	public float Radius1; //Field offset: 0x10
	public byte SurfaceType1; //Field offset: 0x14
	public Vector3 TerrainPosition; //Field offset: 0x18
	public float TerrainSizeX; //Field offset: 0x24
	public float TerrainSizeZ; //Field offset: 0x28
	public int TerrainVerticesCountX; //Field offset: 0x2C
	public int TerrainVerticesCountZ; //Field offset: 0x30
	public Single[] TerrainHeightData; //Field offset: 0x38
	public Byte[] TerrainSurfaceTypeData; //Field offset: 0x40

}

