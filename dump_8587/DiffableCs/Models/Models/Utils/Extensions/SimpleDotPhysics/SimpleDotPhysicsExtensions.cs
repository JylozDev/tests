namespace Models.Utils.Extensions.SimpleDotPhysics;

public static class SimpleDotPhysicsExtensions
{
	private const float _rayLengthEps = 0,0001; //Field offset: 0x0
	private const float _rayLengthSqrEps = 9,999999E-09; //Field offset: 0x0

	public static void CalculatePathData(PhysicsData physicsData, HitBoxesData hitBoxesData, RaycastModel raycastModel, in Vector3 prevPosition, in Vector3 nextPosition, SimpleDotPhysicsState state, int collisionsCount, PhysicsBodyId ownerBodyId, Func<Int32, Boolean> bodyTypeFilter, RaycastResult raycastResult, out float invPathLength) { }

	public static Vector3 CalculatePositionForTs(long ts, in Vector3 sourcePosition, in Vector3 sourceVelocity, long sourceTs, float airResistanceAcceleration, float gravityAcceleration) { }

	public static Vector3 CalculateVelocityForTs(long ts, in Vector3 sourceVelocity, long sourceTs, float airResistanceAcceleration, float gravityAcceleration) { }

}

