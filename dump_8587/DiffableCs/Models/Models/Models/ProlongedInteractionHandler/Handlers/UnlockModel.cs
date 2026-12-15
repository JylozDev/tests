namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class UnlockModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, UnlockEntityModel> _unlockEntities; //Field offset: 0x10
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x18
	private readonly Dictionary<Int32, BreachEntityModel> _breachEntities; //Field offset: 0x20
	private readonly Dictionary<Int32, ContainerModel> _containers; //Field offset: 0x28
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x30
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38
	private readonly ISettlementHelperModel _settlementHelperModel; //Field offset: 0x40
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x48
	private readonly ICharacterSlotsModel _characterSlotsModel; //Field offset: 0x50
	private readonly IClanBattleCharacterTeamModel _clanBattleCharacterTeamModel; //Field offset: 0x58
	private readonly IRobberLocationEventModels _robberLocationEventModels; //Field offset: 0x60
	private readonly PredictionExtraTimeModel _predictionExtraTimeModel; //Field offset: 0x68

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

	public UnlockModel(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel, ISettlementHelperModel settlementHelperModel, IPartyMemberAccessModel partyMemberAccessModel, ICharacterSlotsModel characterSlotsModel, IClanBattleCharacterTeamModel clanBattleCharacterTeamModel, IRobberLocationEventModels robberLocationEventModels, PredictionExtraTimeModel predictionExtraTimeModel) { }

	private bool CheckBreachUnlock(int entityId, BreachEntityModel breachEntityModel, int characterId, IInventoryModel inventoryModel, out long castTime) { }

	private bool CheckEventContainer(int entityId, long now) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	private bool CheckRobberUnlock(int entityId, UnlockEntityModel unlockEntityModel, IInventoryModel inventoryModel, out long castTime) { }

	private bool CheckTargetIsDrillableContainer(int entityId) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	private bool IsCorrectRequirement(int characterId, int entityId, long now, BattleCharacterModel battleCharacterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

	private bool ValidateBreach(int entityId, int characterId, BreachEntityModel breachEntityModel) { }

	private bool ValidateUnlock(UnlockEntityModel unlockEntityModel) { }

}

