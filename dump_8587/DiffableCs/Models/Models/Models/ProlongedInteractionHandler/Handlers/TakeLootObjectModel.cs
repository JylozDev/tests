namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class TakeLootObjectModel : CommonProlongedInteractionHandlerModel
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly CheckTakeLootObjectModel _checkTakeLootObjectModel; //Field offset: 0x18
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x20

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

	public TakeLootObjectModel(WorldEntitiesModel worldEntitiesModel, CheckTakeLootObjectModel checkTakeLootObjectModel, IWorldInterruptModel worldInterruptModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	private bool TryGetLootObject(int entityId, long now, BattleCharacterModel characterModel, IInventoryModel inventoryModel, out ILootObjectModel lootObjectModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

