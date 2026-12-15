namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class TakeLootNodeModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, LootNodeModel> _lootNodes; //Field offset: 0x10
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x18
	private readonly IItemActionsController _itemActionsController; //Field offset: 0x20
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x28
	private readonly PickupLootResult _pickupLootResult; //Field offset: 0x30
	private readonly PickupLootResult _checkPickupNextLootResult; //Field offset: 0x38

	public virtual MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 138
	}

	internal virtual UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 138
	}

	internal virtual UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 141
	}

	public TakeLootNodeModel(WorldEntitiesModel worldEntitiesModel, IItemActionsController itemActionsController, IWorldInterruptModel worldInterruptModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	private bool CheckTakeLoot(IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, LootNodeLootDescription lootNodeLootDescription) { }

	private bool CheckTakeLoot(IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, InventoryItemDescription item, int count) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	private bool TryGetItem(long now, IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, IEquipAmmoModel equipAmmo, EquipSlotsDelaysModel equipSlotsDelays, InventoryItemDescription item, int count) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

