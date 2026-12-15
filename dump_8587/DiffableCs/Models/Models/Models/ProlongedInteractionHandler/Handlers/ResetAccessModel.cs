namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class ResetAccessModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, AccessEntityModel> _accessEntities; //Field offset: 0x10
	private readonly Dictionary<Int32, StaticLootObjectModel> _staticLootObjects; //Field offset: 0x18
	private readonly ComputedLocationDescription _location; //Field offset: 0x20
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x28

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

	public ResetAccessModel(Dictionary<Int32, AccessEntityModel> accessEntities, Dictionary<Int32, StaticLootObjectModel> staticLootObjects, ComputedLocationDescription location, IWorldInterruptModel worldInterruptModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

