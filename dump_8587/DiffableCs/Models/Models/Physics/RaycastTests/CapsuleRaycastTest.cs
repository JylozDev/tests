namespace Models.Physics.RaycastTests;

public static class CapsuleRaycastTest
{

	public static bool IsHit(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, in Vector3 up, float length, float radius) { }

	public static bool IsHit(in float3 rayFrom, in float3 rayDirection, float rayLength, in float3 position, in float3 up, float length, float radius) { }

	public static bool Raycast(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, in Vector3 up, float length, float radius, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	public static bool Raycast(in float3 rayFrom, in float3 rayDirection, float rayLength, in float3 position, in float3 up, float length, float radius, out float3 contactPosition, out float3 contactNormal, out float contactDistance) { }

	private static bool Test(in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, in Vector3 position, in Vector3 up, float length, float radius, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

}

