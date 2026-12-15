namespace Models.Models.ShotArgs;

public static class ShotRules
{
	private const float _raycastEps = 0,01; //Field offset: 0x0

	public static Vector3 CalculateCameraHitPosition(RaycastModel raycastModel, RaycastResult raycastResult, PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 lookDirection, in Vector3 cameraOrigin, PhysicsBodyId ignoreBodyId, float range, float shotStartOffsetFromCamera) { }

	public static float CalculateShotStartOffsetFromCamera(Vector3 cameraPosition, Vector3 shotPosition, Vector3 shotDirection) { }

	public static bool TryCalculateShotHitPosition(RaycastModel raycastModel, RaycastResult raycastResult, PhysicsData physicsData, HitBoxesData hitBoxesData, in Vector3 lookDirection, in Vector3 shotOrigin, in Vector3 cameraHitPosition, float shotStartOffsetFromCamera, PhysicsBodyId ignoreBodyId, out Vector3 hitPosition, out PhysicsBodyId hitBodyId, out float sqrDistance) { }

}

