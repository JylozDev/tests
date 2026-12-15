namespace Tripolygon.UModelerX.UModelerClassic;

public class UModelerMigrationData
{
	public Vector3[] VertexPositions; //Field offset: 0x10
	public Color[] VertexColors; //Field offset: 0x18
	public Vector2[] UVcoords; //Field offset: 0x20
	public Int32[] UVVertexIDs; //Field offset: 0x28
	public UModelerFaceMigrationData[] faceDatas; //Field offset: 0x30
	public Material[] materials; //Field offset: 0x38
	public MirrorMigrationData mirrorData; //Field offset: 0x40
	public string assetPath; //Field offset: 0x48

	public UModelerMigrationData() { }

}

