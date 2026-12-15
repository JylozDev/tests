namespace Models.Physics.RaycastTests;

public static class SphereRaycastTest
{

	public static bool IsHit(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, float radius) { }

	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, float radius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool Test(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, float radius, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

}

