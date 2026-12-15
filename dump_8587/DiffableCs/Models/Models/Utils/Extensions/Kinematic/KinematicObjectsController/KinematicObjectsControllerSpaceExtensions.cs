namespace Models.Utils.Extensions.Kinematic.KinematicObjectsController;

public static class KinematicObjectsControllerSpaceExtensions
{

	private static OBB[] DistantAreasToOBBArray(IReadOnlyList<OBB> distantAreas, in Vector3 plotPosition, in Quaternion plotOrientation) { }

	private static InteractDescription DistantInteractDescriptionToLocationSpace(InteractDescription plotInteractDescription, in Vector3 plotPosition, in Quaternion plotOrientation) { }

	public static KinematicObjectsControllerDescription RecalculateFromPlotSpaceToLocationSpace(KinematicObjectsControllerDescription plotDescription, in Vector3 plotPosition, in Quaternion plotOrientation) { }

}

