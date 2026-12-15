namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController;

public static class KinematicObjectsControllerStateExtensions
{

	public static void InstantTransition(IKinematicObjectsControllerStateModel model, KinematicObjectMovementStateDescription state) { }

	public static bool InTransition(long transitionEndTs) { }

	public static bool InTransition(IKinematicObjectsControllerStateModel model) { }

	public static bool IsInState(IKinematicObjectsControllerStateModel model, KinematicObjectMovementStateDescription state) { }

	public static bool IsInTransitionToState(IKinematicObjectsControllerStateModel model, KinematicObjectMovementStateDescription state) { }

	public static void StartTransition(IKinematicObjectsControllerStateModel model, KinematicObjectsControllerDescription description, KinematicObjectMovementStateDescription state, long transitionStartTs) { }

	public static void StopTransition(IKinematicObjectsControllerStateModel model) { }

}

