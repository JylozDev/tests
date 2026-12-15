namespace Models.Models.ProlongedInteractionHandler.Handlers;

public class UsePointOfInterestModel : CommonProlongedInteractionHandlerModel
{
	private readonly Dictionary<Int32, PointOfInterestModel> _pointsOfInterest; //Field offset: 0x10
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x18
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x20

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
		internal get { } //Length: 1062
	}

	public UsePointOfInterestModel(Dictionary<Int32, PointOfInterestModel> pointsOfInterest, Dictionary<Int32, IInteractEntityModel> interactEntities, IWorldInterruptModel worldInterruptModel) { }

	public virtual bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole) { }

	public virtual MutuallyExclusiveProcessesDescription get_Process() { }

	internal virtual UseEntityCommandDescription get_StartCommand() { }

	internal virtual UseEntityCommandDescription get_StopCommand() { }

	public virtual void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel) { }

	public virtual bool TryFinishPrediction(long now, BattleCharacterModel characterModel) { }

	public virtual bool TryGetTargetPosition(int entityId, out Vector3 position) { }

}

