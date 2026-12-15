namespace Models.Utils.Extensions;

public static class LookDirectionExtensions
{

	public static Vector3 CalculateDirection(float yaw, float pitch) { }

	public static float CalculatePitch(float y) { }

	public static float CalculateYaw(float x, float z) { }

	public static void Set(Vector3 direction, LookDirectionModel lookDirectionModel, ReplicatedLookDirectionModel replicatedLookDirectionModel) { }

	public static void Set(float yaw, float pitch, LookDirectionModel lookDirectionModel, ReplicatedLookDirectionModel replicatedLookDirectionModel) { }

	private static void Set(in Vector3 lookDirection, float yaw, float pitch, LookDirectionModel lookDirectionModel, ReplicatedLookDirectionModel replicatedLookDirectionModel) { }

}

