namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class UnlockWithLockpickModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, UnlockEntityModel> _unlockEntities; //Field offset: 0x10
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x18
	private readonly Dictionary<Int32, ContainerModel> _containers; //Field offset: 0x20
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x28
	private readonly PredictionExtraTimeModel _predictionExtraTimeModel; //Field offset: 0x30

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
		internal get { } //Length: 138
	}

	public UnlockWithLockpickModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, PredictionExtraTimeModel predictionExtraTimeModel) { }

	private bool CheckEventOrDrillContainer(int entityId) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	private bool CheckLockpickUnlock(int entityId, IInventoryModel inventoryModel, out long castTime) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

	private bool ValidateUnlock(long now, int entityId, BattleCharacterModel battleCharacterModel) { }

}

