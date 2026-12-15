namespace Models.Models.YawTowardsWorldObjects;

public class YawTowardsWorldObjectsModel
{
	private readonly IPositionModel _characterPosition; //Field offset: 0x10
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0x18
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x20

	public YawTowardsWorldObjectsModel(IPositionModel characterPosition, BreakColliderModel breakColliderModel, ProlongedInteractionModel prolongedInteractionModel) { }

	private float GetCharactersYawTowardsObject(float objectX, float objectZ) { }

	public bool TryGetYawTowardsObjectOfInteractionIfAny(WorldEntitiesModel worldEntitiesModel, CommonProlongedInteractionHandlersModel prolongedInteractionHandlers, out float yaw) { }

}

