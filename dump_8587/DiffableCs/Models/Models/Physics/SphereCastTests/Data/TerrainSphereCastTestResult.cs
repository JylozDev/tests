namespace Models.Physics.SphereCastTests.Data;

public class TerrainSphereCastTestResult
{
	public int ContactsCount; //Field offset: 0x10
	public Int32[] ContactTriangleIndexA; //Field offset: 0x18
	public Int32[] ContactTriangleIndexB; //Field offset: 0x20
	public Int32[] ContactTriangleIndexC; //Field offset: 0x28
	public Vector3[] ContactPosition; //Field offset: 0x30
	public Vector3[] ContactNormal; //Field offset: 0x38
	public Single[] ContactDistance; //Field offset: 0x40

	public TerrainSphereCastTestResult(int capacity = 8) { }

}

