namespace Tripolygon.UModelerX.Runtime;

public class BarycentricCoords
{
	public List<Vector3> positions; //Field offset: 0x10
	public List<Vector3> barycentricCoords; //Field offset: 0x18
	public Int32[] triangles; //Field offset: 0x20
	public int faceID; //Field offset: 0x28
	public PlaneEx plane; //Field offset: 0x2C

	public BarycentricCoords(EdMesh edMesh, int faceID) { }

	public static Vector3 CalculateBarycentric(Vector3 barycentricCoord, Vector3[] vector3Array) { }

	public static Vector2 CalculateBarycentric(Vector3 barycentricCoord, Vector2[] vector2Array) { }

	public static Vector3 CalculateBarycentric(Vector3 barycentricCoord, Vector3[] vector3Array, int positionOffset) { }

	public ValueTuple<Vector3, Int32> GetBarycentricCoord(Vector3 position, bool nearest = false) { }

	public ValueTuple<Vector3, Int32> GetBarycentricCoordInRemesh(Vector3 position, bool nearest = false) { }

	public static ValueTuple<Vector3, Int32> GetBarycentricCoords(Vector3[] vertices, Vector3 inPoint, bool nearest = false) { }

	public Vector2 GetCalculateBarycentricUV(EdMesh edMesh, Vector3 barycentricCoord, int positionIndex, int uvChannel) { }

}

