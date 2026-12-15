namespace Tripolygon.UModelerX.Runtime;

public class FFDImpl
{

	public FFDImpl() { }

	private static Vector3 CubeBezier(Vector3 P0, Vector3 P1, Vector3 P2, Vector3 P3, float t) { }

	public static EdMesh ExecuteFFD(EdMesh inEdMesh, EdMesh outMesh, int segment, Properties properties) { }

	public static void FFDTransform(EdMesh outEdMesh, Vector3[] points, int segment, Vector3 boundMin, Vector3 boundMax) { }

	private static Vector3 QuadraticBezier(Vector3 P0, Vector3 P1, Vector3 P2, float t) { }

}

