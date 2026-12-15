namespace Models.Models.InteractRaycast;

public class InteractRaycastModel
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly RaycastModel _raycastModel; //Field offset: 0x18
	private readonly SphereCastModel _sphereCastModel; //Field offset: 0x20

	public InteractRaycastModel(PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, SphereCastModel sphereCastModel) { }

	public bool CheckRaycast(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, IInteractEntityModel interactEntityModel, BattleCharacterCameraModel camera) { }

	public bool CheckRaycast(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, IInteractEntityModel interactEntityModel, BattleCharacterCameraModel camera, out Vector3 contactPosition, out PhysicsBodyId contactBodyId) { }

	public bool CheckRaycast(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, BattleCharacterCameraModel camera, Vector3 interactEntityPosition, HashSet<PhysicsBodyId> ignoreBodies, out Vector3 contactPosition, out PhysicsBodyId contactBodyId) { }

	public Vector3 GetCameraPosition(long now, IPositionModel positionModel, LookDirectionModel lookDirectionModel, BattleCharacterCameraModel camera) { }

}

