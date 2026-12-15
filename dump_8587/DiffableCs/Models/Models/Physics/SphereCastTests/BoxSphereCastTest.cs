namespace Models.Physics.SphereCastTests;

public static class BoxSphereCastTest
{
	private static readonly Single[] _floatData; //Field offset: 0x0

	private static BoxSphereCastTest() { }

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, float width, float height, float length) { }

	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, float width, float height, float length, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool Test(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, float width, float height, float length, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

}

