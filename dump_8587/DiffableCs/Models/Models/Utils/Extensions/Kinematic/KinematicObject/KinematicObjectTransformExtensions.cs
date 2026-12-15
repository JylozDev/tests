namespace Models.Utils.Extensions.Kinematic.KinematicObject;

public static class KinematicObjectTransformExtensions
{

	public static Quaternion CalculateOrientationFromMovementByNormalizedTime(KinematicObjectMovementDescription movement, float normalizedTime) { }

	public static Vector3 CalculatePositionFromMovementByNormalizedTime(KinematicObjectMovementDescription movement, float normalizedTime) { }

	public static ValueTuple<Vector3, Quaternion> CalculateTransformFromMovementByNormalizedTime(KinematicObjectMovementDescription movement, float normalizedTime) { }

}

