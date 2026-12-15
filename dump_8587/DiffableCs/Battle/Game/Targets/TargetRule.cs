namespace Game.Targets;

public class TargetRule
{

	public TargetRule() { }

	public static bool ComparePriorityAndDistance(float oldDistance, ITargetProvider oldTarget, float distance, ITargetProvider target) { }

	public static Vector3 GetSourcePosition(PlayerEntityModel player, Dictionary<Int32, VehicleModel> vehicles) { }

}

