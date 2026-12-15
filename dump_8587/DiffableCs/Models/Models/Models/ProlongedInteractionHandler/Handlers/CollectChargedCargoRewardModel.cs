namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class CollectChargedCargoRewardModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, CargoChargeWorkbenchModel> _cargoChargeWorkbenches; //Field offset: 0x10
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x18
	private readonly IItemActionsController _itemActionsController; //Field offset: 0x20
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x28
	private readonly PickupLootResult _pickupLootResult; //Field offset: 0x30

	public virtual MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StartCommand
	{
		internal get { } //Length: 141
	}

	internal virtual UseEntityCommandDescription StopCommand
	{
		internal get { } //Length: 141
	}

	public CollectChargedCargoRewardModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, IItemActionsController itemActionsController, SettlementBonusModel settlementBonusModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	private bool CheckTakeRewardFromNextCargo(IInventoryModel inventory, IEquipSlotsModel equipSlots, IPocketsModel pockets, CargoChargeWorkbenchModel cargoChargeWorkbenchModel) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

