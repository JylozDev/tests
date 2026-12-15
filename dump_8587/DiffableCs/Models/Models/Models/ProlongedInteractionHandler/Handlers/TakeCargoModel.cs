namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class TakeCargoModel : CommonProlongedInteractionHandlerModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly Dictionary<Int32, CargoModel> _cargos; //Field offset: 0x18
	private readonly Dictionary<Int32, IBuildingCargoModel> _buildingCargos; //Field offset: 0x20
	private readonly Dictionary<Int32, CollectionTableRewardModel> _collectionCargos; //Field offset: 0x28
	private readonly Dictionary<Int32, CargoOpenWorkbenchSlotModel> _cargoOpenWorkbenchSlots; //Field offset: 0x30
	private readonly Dictionary<Int32, CargoExchangeWorkbenchSlotModel> _cargoExchangeWorkbenchSlots; //Field offset: 0x38
	private readonly Dictionary<Int32, CargoProductionWorkbenchResultCargoSlotModel> _cargoProductionWorkbenchResultCargoSlots; //Field offset: 0x40
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x48
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x50
	private readonly Dictionary<Int32, VehicleTrunkInventoriesModel> _vehicleTrunkInventories; //Field offset: 0x58
	private readonly Dictionary<Int32, VehicleLootEntityInventoryModel> _vehicleLootInventories; //Field offset: 0x60
	private readonly Dictionary<Int32, CargoInventorySlotModel> _cargoInventorySlots; //Field offset: 0x68
	private readonly Dictionary<Int32, SubscribeEntityModel> _subscribeEntities; //Field offset: 0x70
	private readonly Dictionary<Int32, VehicleTrunkInventoriesModel> _vehicleTrunkInventoriesModelByCargoInventorySlot; //Field offset: 0x78
	private readonly Dictionary<Int32, VehicleLootEntityInventoryModel> _vehicleLootInventoryByCargoInventorySlot; //Field offset: 0x80
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> _furnitureLootInventoryByCargoInventorySlot; //Field offset: 0x88
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> _buildingLootInventoryByCargoInventorySlot; //Field offset: 0x90
	private readonly Dictionary<Int32, ShelvingModel> _shelvingByCargoInventorySlot; //Field offset: 0x98
	private readonly Dictionary<Int32, FurnitureLootEntityInventoryModel> _furnitureLootEntityInventories; //Field offset: 0xA0
	private readonly Dictionary<Int32, BuilderLootEntityInventoryModel> _buildingLootEntityInventories; //Field offset: 0xA8
	private readonly Dictionary<Int32, LocationEventCargoSpawnPointModel> _locationEventCargoSpawnPoints; //Field offset: 0xB0
	private readonly IPrimitiveModel<LocationEventDescription> _locationEventDescriptionModel; //Field offset: 0xB8
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0xC0
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0xC8

	public virtual MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 138
	}

	internal virtual UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 141
	}

	public TakeCargoModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, CrouchStandUpModel crouchStandUpModel, IPrimitiveModel<LocationEventDescription> locationEventDescriptionModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	private bool CheckInteractWithCargoSlot(int slotId, int characterId) { }

	private bool CheckInteractWithShelvingInventory(ShelvingModel shelvingModel, int characterId) { }

	private bool CheckInteractWithSubscribeEntity(int subscribeEntityId, int characterId) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	private bool TryGetCargo(int entityId, int characterEntityId, long now, out CargoDescription cargo, out int cumulativePoints) { }

	private bool TryGetTakeTime(int entityId, int characterEntityId, long now, out long takeTime) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

