namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class ArrestModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x10
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x18
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x20
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x28
	private readonly CrouchStandUpModel _crouchStandUpModel; //Field offset: 0x30
	private readonly IAssistingCopsFinderModel _assistingCopsFinder; //Field offset: 0x38
	private readonly bool _isServer; //Field offset: 0x40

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

	public ArrestModel(WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel, IWorldInterruptModel worldInterruptModel, CrouchStandUpModel crouchStandUpModel, IAssistingCopsFinderModel assistingCopsFinder, bool isServer) { }

	private bool CanBeArrested(BattleCharacterModel targetEntity) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

