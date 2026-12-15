namespace Tripolygon.UModelerX.Runtime;

internal class ArrayModifierImpl
{

	public ArrayModifierImpl() { }

	private static List<Single> CalculateLinearOffset(Properties properties) { }

	private static void CalculateRadialOffset(Properties properties, Transform tm, out List<Quaternion>& rotations) { }

	private static Vector3 GetRotatedPosition(Vector3 pos, Vector3 cor, Quaternion rot, bool rotationConstraints) { }

	public static EdMesh LinearArray(EdMesh inEdMesh, EdMesh outEdMesh, Properties properties) { }

	public static EdMesh RadialArray(EdMesh inEdMesh, EdMesh outEdMesh, Transform tm, Properties properties) { }

	private static void RotateVectorByDegree(Vector3 vector, Vector3 axis, float degrees, out Vector3 rotatedVector, out Quaternion rotation) { }

}

