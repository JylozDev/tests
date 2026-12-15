namespace Models.Models.ChangeSubscribeEntity;

public class ChangeSubscribeEntityModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x18
	private readonly List<Int32> _idsToRemove; //Field offset: 0x20

	public ChangeSubscribeEntityModel(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel) { }

	private bool CheckRaycast(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel, long now) { }

	public bool CheckStartSubscribe(int subscriberId, int subscribeEntityId, long now) { }

	public bool CheckSubscribeDistance(int subscriberId, int subscribeEntityId) { }

	private bool CheckSubscribeDistanceStart(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel) { }

	private bool CheckSubscribeDistanceStop(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel) { }

	public bool CheckSubscribeFilter(int subscriberId, int subscribeEntityId) { }

	private bool CheckSubscribeFilter(BattleCharacterModel battleCharacterModel, SubscribeEntityModel subscribeEntityModel) { }

	private void RemovePlotContainerInteractingCharacter(int characterId, int subscribeEntityId) { }

	private void RemoveStorageBoxInteractingCharacter(int characterId, int subscribeEntityId) { }

	public void RemoveSubscribeEntity(int subscribeEntityId) { }

	public void RemoveSubscriber(int subscriberId) { }

	private void RemoveVehicleTrunkInteractingCharacter(int characterId, int vehicleTrunkId) { }

	public void StartSubscribe(int subscriberId, int subscribeEntityId) { }

	public void StopSubscribe(int subscriberId, int subscribeEntityId) { }

	private bool TryGetTrunkOpenedModel(int vehicleEntityId, out InteractableObjectOpenedModel trunkOpenedModel) { }

}

