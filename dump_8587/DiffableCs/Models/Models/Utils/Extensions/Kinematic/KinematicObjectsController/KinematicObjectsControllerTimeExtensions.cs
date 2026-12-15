namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController;

public static class KinematicObjectsControllerTimeExtensions
{

	public static float CalculateNormalizedTime(long now, KinematicObjectsControllerDescription description, KinematicObjectMovementStateDescription state, long transitionEndTs) { }

	public static float CalculateNormalizedTime(long now, KinematicObjectMovementStateDescription state, long transitionEndTs, long transitionDuration) { }

	public static float CalculateNormalizedTimeForState(KinematicObjectMovementStateDescription state) { }

	public static float CalculateNormalizedTimeForTransition(long now, KinematicObjectMovementStateDescription state, long transitionEndTs, long transitionDuration) { }

}

