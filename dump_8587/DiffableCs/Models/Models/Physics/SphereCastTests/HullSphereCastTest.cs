namespace Models.Physics.SphereCastTests;

public static class HullSphereCastTest
{
	private static NativeHashSet<Int32> _edgesForPass2; //Field offset: 0x0

	public static bool IsHit(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, in HullShapeData hull) { }

	public static bool SphereCast(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, in HullShapeData hull, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

	private static bool Test(in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, in Vector3 position, in Quaternion orientation, in HullShapeData hull, bool isHitCheckOnly, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance) { }

}

