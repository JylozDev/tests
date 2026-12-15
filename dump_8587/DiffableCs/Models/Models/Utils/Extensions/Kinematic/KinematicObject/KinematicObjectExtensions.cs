namespace Models.Utils.Extensions.Kinematic.KinematicObject;

public static class KinematicObjectExtensions
{

	public static void AwakeNonStaticContacts(KinematicObjectModel kinematicObject, PhysicsSceneModel physicsSceneModel) { }

	public static bool Move(KinematicObjectModel kinematicObject, in Vector3 position, in Quaternion orientation, PhysicsSceneModel physicsSceneModel, float dt) { }

	public static bool Warp(KinematicObjectModel kinematicObject, in Vector3 position, in Quaternion orientation, PhysicsSceneModel physicsSceneModel) { }

	public static void WarpColliders(KinematicObjectModel kinematicObject, PhysicsSceneModel physicsSceneModel) { }

}

