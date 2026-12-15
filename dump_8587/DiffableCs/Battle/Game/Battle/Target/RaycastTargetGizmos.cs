namespace Game.Battle.Target;

public static class RaycastTargetGizmos
{

	private static void DrawArc(Vector3 start, float angle, Vector3 axis, int segments) { }

	public static void OnDrawGizmos(Transform transform, Vector3 center, Vector3 faceDirection, float coneAngle, float coneLength = 1,5, int segments = 12) { }

	public static void OnDrawGizmos(Transform transform, Vector3 center, RaycastTargetOptions options, float coneLength = 1,5, int segments = 12) { }

}

