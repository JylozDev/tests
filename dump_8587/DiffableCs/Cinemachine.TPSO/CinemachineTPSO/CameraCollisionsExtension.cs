namespace CinemachineTPSO;

internal static class CameraCollisionsExtension
{
	private static readonly SphereCastResult _sphereCastResult; //Field offset: 0x0

	private static CameraCollisionsExtension() { }

	public static Vector3 CalculateCameraShoulder(in Vector3 from, in Vector3 to, float cameraRadius, LayerMask layerMask, in string ignoreTag, float collisionCorrectionEps, ref float collisionCorrection) { }

	public static Vector3 ResolveCollisionsOnCameraLine(in Vector3 shoulderPosition, in Vector3 expectedCameraPosition, float deltaTime, float cameraRadius, LayerMask layerMask, in string ignoreTag, float dampingIntoCollision, float dampingFromCollision, float collisionCorrectionEps, ref float collisionCorrection) { }

}

